#!/usr/bin/env bash
set -eu
proyecto="$(cd "$(dirname "$0")" && pwd)"
motor="${UNITY_EDITOR_DIR:-$HOME/Unity/Hub/Editor/6000.3.28f1/Editor}"
if [[ ! -x "$motor/Unity" ]]; then
  echo 'Abre Unity Hub, agrega esta carpeta y selecciona Unity 6000.3.28f1.'
  exit 1
fi
exec "$motor/Unity" -projectPath "$proyecto" -executeMethod MonteHua.HuaEditor.Open
