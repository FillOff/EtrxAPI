"""Refreshes Codeforces session cookies via a real (headed under Xvfb) Chromium login.

Writes an atomic JSON snapshot consumed by broker.py.
"""
import json
import os
import sys
import tempfile
import time
from urllib.parse import unquote, urlsplit

from playwright.sync_api import sync_playwright

MAIN_URL = 'https://codeforces.com/enter'
IOI_URL = 'https://ioi.contest.codeforces.com/enter'


def get_proxy_config():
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
    server = f'{scheme}://{parts.hostname}'
    if parts.port:
        server += f':{parts.port}'
    config = {'server': server}
    if parts.username:
        config['username'] = unquote(parts.username)
    if parts.password:
        config['password'] = unquote(parts.password)
    return config


def try_click_turnstile(page):
    for frame in page.frames:
        if 'challenges.cloudflare.com' not in frame.url:
            continue
        try:
            checkbox = frame.locator('input[type="checkbox"]').first
            if checkbox.count() > 0:
                checkbox.click(timeout=1500, force=True)
        except Exception:
            pass


def login(page, url):
    page.goto(url, wait_until='domcontentloaded', timeout=60000)
    form_selector = 'input[name="handleOrEmail"]'

    deadline = time.time() + 75
    while time.time() < deadline:
        if page.locator(form_selector).count() > 0:
            break
        try_click_turnstile(page)
        time.sleep(3)

    if page.locator(form_selector).count() == 0:
        raise RuntimeError(f'Codeforces login form did not appear at {page.url}')

    page.fill('input[name="handleOrEmail"]', os.environ['CODEFORCES_LOGIN'])
    page.fill('input[name="password"]', os.environ['CODEFORCES_PASSWORD'])
    page.click('button[type="submit"], input[type="submit"]')
    page.wait_for_load_state('domcontentloaded', timeout=60000)
    page.wait_for_timeout(2000)

    page.goto('https://codeforces.com/' if 'codeforces.com/enter' in url and 'ioi.' not in url
              else 'https://ioi.contest.codeforces.com/', wait_until='domcontentloaded', timeout=60000)
    page.wait_for_timeout(2000)
    html = page.content()
    if '/logout' not in html and '>Выйти<' not in html and '>Log out<' not in html:
        raise RuntimeError(f'Codeforces login did not produce an authenticated session for {url}')


def collect_cookies(context, origin):
    return context.cookies([origin])


def to_map(cookies):
    result = {}
    for c in cookies:
        if 'codeforces.com' in c.get('domain', ''):
            result[c['name']] = c['value']
    return result


def main():
    output_path = sys.argv[1]
    login_name = os.environ.get('CODEFORCES_LOGIN', '').strip()
    password = os.environ.get('CODEFORCES_PASSWORD', '')
    if not login_name or not password:
        raise RuntimeError('CODEFORCES_LOGIN and CODEFORCES_PASSWORD must be configured')

    executable = os.environ.get('BROWSER_EXECUTABLE_PATH') or None
    kwargs = dict(
        headless=False,
        args=[
            '--disable-blink-features=AutomationControlled',
            '--no-sandbox',
            '--disable-dev-shm-usage',
            '--window-position=2000,2000',
        ],
        ignore_default_args=['--enable-automation'],
    )
    if executable:
        kwargs['executable_path'] = executable
    proxy = get_proxy_config()
    if proxy:
        kwargs['proxy'] = proxy
        print(f'Using proxy {proxy["server"]} for browser login', flush=True)

    with sync_playwright() as p:
        browser = p.chromium.launch(**kwargs)
        try:
            context = browser.new_context(viewport={'width': 1280, 'height': 800}, locale='ru-RU')
            page = context.new_page()
            page.set_default_timeout(30000)
            login(page, MAIN_URL)
            user_agent = page.evaluate('() => navigator.userAgent')
            main_cookies = to_map(collect_cookies(context, 'https://codeforces.com'))

            ioi_cookies = {}
            try:
                login(page, IOI_URL)
                ioi_cookies = to_map(collect_cookies(context, 'https://ioi.contest.codeforces.com'))
            except Exception as exc:
                print(f'IOI Codeforces login skipped: {exc}', flush=True)

            payload = {
                'userAgent': user_agent,
                'cookies': main_cookies,
                'ioiCookies': ioi_cookies,
                'savedAt': time.time(),
            }
            directory = os.path.dirname(os.path.abspath(output_path))
            fd, tmp_path = tempfile.mkstemp(dir=directory, suffix='.tmp')
            try:
                with os.fdopen(fd, 'w', encoding='utf-8') as fh:
                    json.dump(payload, fh)
                os.replace(tmp_path, output_path)
            finally:
                if os.path.exists(tmp_path):
                    os.remove(tmp_path)
        finally:
            browser.close()


if __name__ == '__main__':
    main()
