import functools
import html
import json
import os
import re
import subprocess
import sys
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import parse_qs, quote, unquote, urlparse, urlsplit

from curl_cffi import requests

DATA_DIR = Path(os.environ.get('DATA_DIR', '/data'))
if not DATA_DIR.is_absolute() and os.name == 'nt':
    DATA_DIR = Path.cwd() / DATA_DIR
DATA_DIR.mkdir(parents=True, exist_ok=True)
COOKIES_FILE = DATA_DIR / 'cookies.json'
SCRIPT_DIR = Path(__file__).resolve().parent

PORT = int(os.environ.get('PORT', '8080'))
DEFAULT_UA = (
    'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 '
    '(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36'
)

_pre_re = re.compile(r'<pre\b[^>]*id=["\']program-source-text["\'][^>]*>(.*?)</pre>', re.S)
_open_pre_re = re.compile(r'<pre\b[^>]*id=["\']program-source-text["\'][^>]*>', re.S)
_lang_re = re.compile(r'\blang-([^\s"\']+)')
_title_re = re.compile(r'<title>(.*?)</title>', re.S)
_tag_re = re.compile(r'<[^>]+>')

_refresh_lock = threading.Lock()


def get_proxy_url():
    raw = (os.environ.get('CODEFORCES_PROXY')
           or os.environ.get('HTTPS_PROXY')
           or os.environ.get('https_proxy')
           or os.environ.get('HTTP_PROXY')
           or os.environ.get('http_proxy')
           or '').strip()
    if not raw:
        return None
    parts = urlsplit(raw)
    if not parts.hostname:
        return None
    scheme = parts.scheme or 'http'
    auth = ''
    if parts.username:
        auth = quote(unquote(parts.username), safe='')
        if parts.password:
            auth += ':' + quote(unquote(parts.password), safe='')
        auth += '@'
    port = f':{parts.port}' if parts.port else ''
    return f'{scheme}://{auth}{parts.hostname}{port}'


def load_state():
    try:
        with open(COOKIES_FILE, 'r', encoding='utf-8') as fh:
            data = json.load(fh)
        if data.get('cookies'):
            return data
    except Exception:
        pass
    return None


def refresh_cookies(force=False):
    with _refresh_lock:
        existing = load_state()
        if not force and existing and time.time() - existing.get('savedAt', 0) < 90:
            return existing
        try:
            subprocess.run(
                [sys.executable, str(SCRIPT_DIR / 'refresh_cookies.py'), str(COOKIES_FILE)],
                check=True,
                timeout=210,
            )
        except subprocess.TimeoutExpired as exc:
            raise RuntimeError('Timed out while refreshing the Codeforces session.') from exc
        except subprocess.CalledProcessError as exc:
            raise RuntimeError('Could not refresh the Codeforces session in a browser.') from exc

        updated = load_state()
        if not updated:
            raise RuntimeError('Cookie refresh script did not produce a session snapshot.')
        return updated


def is_challenge(text):
    title = _title_re.search(text)
    return 'Just a moment' in text or (title and 'Один момент' in title.group(1))


def build_url(contest_id, submission_id, gym, source_kind):
    if source_kind.upper() == 'IOI':
        return (
            f'https://ioi.contest.codeforces.com/group/32KGsXgiKA'
            f'/contest/{contest_id}/submission/{submission_id}'
        )
    kind = 'gym' if gym else 'contest'
    return f'https://codeforces.com/{kind}/{contest_id}/submission/{submission_id}'


def parse_source(page_html):
    match = _pre_re.search(page_html)
    if not match:
        return None
    opening = _open_pre_re.search(page_html)
    lang_match = _lang_re.search(opening.group(0)) if opening else None
    inner = re.sub(r'<br\s*/?>', '\n', match.group(1))
    text = html.unescape(_tag_re.sub('', inner))
    text = text.replace('\r\n', '\n').replace('\r', '\n')
    return text, lang_match.group(1) if lang_match else None


def fetch_once(url, cookies, user_agent, is_ioi):
    proxy_url = get_proxy_url()
    kwargs = {}
    if proxy_url:
        kwargs['proxies'] = {'http': proxy_url, 'https': proxy_url}
    r = requests.get(
        url,
        impersonate='chrome131',
        cookies=cookies,
        headers={
            'User-Agent': user_agent,
            'Accept': 'text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8',
            'Accept-Language': 'ru-RU,ru;q=0.9,en;q=0.8',
        },
        allow_redirects=True,
        timeout=35,
        **kwargs,
    )
    if r.status_code == 200 and not is_challenge(r.text):
        parsed = parse_source(r.text)
        if parsed is not None:
            return parsed
    return None


@functools.lru_cache(maxsize=512)
def get_source_cached(contest_id, submission_id, gym, source_kind):
    url = build_url(contest_id, submission_id, gym, source_kind)
    is_ioi = source_kind.upper() == 'IOI'

    state = load_state()
    if not state:
        state = refresh_cookies()

    key = 'ioiCookies' if is_ioi else 'cookies'
    cookies = state.get(key) or state.get('cookies', {})
    user_agent = state.get('userAgent') or DEFAULT_UA

    parsed = fetch_once(url, cookies, user_agent, is_ioi)
    if parsed is None:
        state = refresh_cookies(force=True)
        cookies = state.get(key) or state.get('cookies', {})
        user_agent = state.get('userAgent') or DEFAULT_UA
        parsed = fetch_once(url, cookies, user_agent, is_ioi)

    if parsed is None:
        raise SourceUnavailable('Solution source is not available on Codeforces.')

    source_text, language = parsed
    return {'source': source_text, 'language': language}


class SourceUnavailable(Exception):
    pass


class Handler(BaseHTTPRequestHandler):
    def log_message(self, fmt, *args):
        sys.stdout.write('%s - %s\n' % (self.address_string(), fmt % args))
        sys.stdout.flush()

    def send_json(self, status, payload):
        body = json.dumps(payload, ensure_ascii=False).encode('utf-8')
        self.send_response(status)
        self.send_header('Content-Type', 'application/json; charset=utf-8')
        self.send_header('Content-Length', str(len(body)))
        self.send_header('Cache-Control', 'no-store')
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        parsed = urlparse(self.path)
        if parsed.path == '/health':
            self.send_json(200, {'status': 'ok', 'hasSession': load_state() is not None})
            return

        if parsed.path != '/source':
            self.send_json(404, {'error': 'Not found'})
            return

        query = parse_qs(parsed.query)
        try:
            contest_id = int(query.get('contestId', ['0'])[0])
            submission_id = int(query.get('submissionId', ['0'])[0])
        except ValueError:
            self.send_json(400, {'error': 'contestId and submissionId must be integers'})
            return

        if contest_id <= 0 or submission_id <= 0:
            self.send_json(400, {'error': 'contestId and submissionId must be positive'})
            return

        gym = query.get('gym', ['false'])[0].lower() == 'true'
        source_kind = query.get('source', [''])[0][:32]

        try:
            result = get_source_cached(contest_id, submission_id, gym, source_kind)
            self.send_json(200, result)
        except SourceUnavailable as exc:
            self.send_json(404, {'error': str(exc)})
        except Exception as exc:
            print(f'Error fetching source: {exc}', flush=True)
            self.send_json(503, {'error': 'Solution source service is temporarily unavailable.'})


if __name__ == '__main__':
    server = ThreadingHTTPServer(('0.0.0.0', PORT), Handler)
    print(f'Codeforces source broker listening on port {PORT}', flush=True)
    server.serve_forever()
