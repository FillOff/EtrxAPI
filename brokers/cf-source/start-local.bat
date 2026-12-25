@echo off
setlocal
title ETRX Codeforces source broker (local)

set "DIR=%~dp0"
set "VENV_PY=%DIR%.venv\Scripts\python.exe"

if not exist "%VENV_PY%" (
  echo Creating Python virtual environment...
  python -m venv "%DIR%.venv" || exit /b 1
  "%VENV_PY%" -m pip install --no-cache-dir -r "%DIR%requirements.txt" || exit /b 1
)

if not defined CODEFORCES_LOGIN set "CODEFORCES_LOGIN=dl_gsu_by_etr"
if not defined CODEFORCES_PASSWORD set "CODEFORCES_PASSWORD=12345"
if not defined DATA_DIR set "DATA_DIR=%DIR%data"
if not defined PORT set "PORT=8765"

cd /d "%DIR%"
"%VENV_PY%" broker.py
