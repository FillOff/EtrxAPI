import os
import subprocess
import sys
import time

DISPLAY = ':99'
SOCKET_PATH = '/tmp/.X11-unix/X99'


def main():
    # A previous container run may leave a stale Xvfb lock/socket in the writable layer.
    for stale in (SOCKET_PATH, '/tmp/.X99-lock', '/tmp/.X11-unix/X99'):
        try:
            os.remove(stale)
        except FileNotFoundError:
            pass

    xvfb = subprocess.Popen([
        'Xvfb', DISPLAY,
        '-screen', '0', '1280x1024x24',
        '-ac',
        '-nolisten', 'tcp',
    ])
    deadline = time.time() + 15
    while time.time() < deadline:
        if xvfb.poll() is not None:
            raise RuntimeError(f'Xvfb exited with code {xvfb.returncode}')
        if os.path.exists(SOCKET_PATH):
            break
        time.sleep(0.1)

    if not os.path.exists(SOCKET_PATH):
        raise RuntimeError('Timed out waiting for Xvfb socket')

    os.environ['DISPLAY'] = DISPLAY
    os.execv(sys.executable, [sys.executable, os.path.join(os.path.dirname(__file__), 'broker.py')])


if __name__ == '__main__':
    main()
