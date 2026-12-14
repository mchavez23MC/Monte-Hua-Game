# Revisa que los scripts del juego compilen sin abrir Unity.
$proyecto = Split-Path $PSScriptRoot -Parent
$motor = if ($env:UNITY_EDITOR_DIR) { $env:UNITY_EDITOR_DIR } else { "C:\Program Files\Unity 6000.6.8f1\Editor" }
$mono = Join-Path $motor "Data\MonoBleedingEdge"
$modulos = Join-Path $motor "Data\Managed\UnityEngine"
$ui = "$proyecto\Library\ScriptAssemblies"
if (-not (Test-Path "$ui\UnityEngine.UI.dll")) { Write-Output "Falta UnityEngine.UI.dll: abre el proyecto una vez en Unity."; exit 2 }

$refs = @("-r:$motor\Data\NetStandard\ref\2.1.0\netstandard.dll", "-r:$ui\UnityEngine.UI.dll")
$refs += Get-ChildItem "$modulos\UnityEngine*.dll" | ForEach-Object { "-r:$($_.FullName)" }
$juego = Get-ChildItem "$proyecto\Assets\Scripts" -Recurse -Filter *.cs | ForEach-Object { $_.FullName }
$temp = New-Item -ItemType Directory -Force "$proyecto\Temp\Compilar"
$salida = "$temp\MonteHuaJuego.dll"
& "$mono\bin\mono.exe" "$mono\lib\mono\4.5\csc.exe" -nologo -noconfig -nostdlib -target:library -langversion:9 "-out:$salida" $refs $juego
$codigo = $LASTEXITCODE
if ($codigo -eq 0) {
    $editor = Get-ChildItem "$proyecto\Assets\Editor" -Filter *.cs | ForEach-Object { $_.FullName }
    $refsEditor = $refs + @("-r:$salida", "-r:$motor\Data\Managed\UnityEditor.dll", "-r:$ui\UnityEditor.UI.dll")
    $refsEditor += Get-ChildItem "$modulos\UnityEditor*.dll" | ForEach-Object { "-r:$($_.FullName)" }
    $salidaEditor = "$temp\MonteHuaEditor.dll"
    & "$mono\bin\mono.exe" "$mono\lib\mono\4.5\csc.exe" -nologo -noconfig -nostdlib -target:library -langversion:9 "-out:$salidaEditor" $refsEditor $editor
    $codigo = $LASTEXITCODE
    Remove-Item $salidaEditor -ErrorAction SilentlyContinue
}
Remove-Item $salida -ErrorAction SilentlyContinue
if ($codigo -eq 0) { Write-Output "COMPILA: OK" } else { Write-Output "COMPILA: ERROR" }
exit $codigo
