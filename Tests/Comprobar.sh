#!/usr/bin/env bash
set -eu
proyecto="$(cd "$(dirname "$0")/.." && pwd)"
motor="${UNITY_EDITOR_DIR:-$HOME/Unity/Hub/Editor/6000.6.8f1/Editor}"
mono="$motor/Data/MonoBleedingEdge"
temporal="$(mktemp -d)"
trap 'rm -f "$temporal/Pruebas.exe"; rmdir "$temporal"' EXIT
"$mono/bin/mono" "$mono/lib/mono/4.5/csc.exe" -nologo -out:"$temporal/Pruebas.exe" "$proyecto/Assets/Scripts/Nivel1/Dojo.cs" "$proyecto/Assets/Scripts/Comun/IDaniable.cs" "$proyecto"/Assets/Scripts/Nivel1/*Seal.cs "$proyecto/Tests/Tests.cs"
"$mono/bin/mono" "$temporal/Pruebas.exe"
