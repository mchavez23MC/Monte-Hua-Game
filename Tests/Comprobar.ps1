# Compila y corre las pruebas de Dojo en Windows con el Mono que trae Unity.
$proyecto = Split-Path $PSScriptRoot -Parent
$motor = if ($env:UNITY_EDITOR_DIR) { $env:UNITY_EDITOR_DIR } else { "C:\Program Files\Unity 6000.6.8f1\Editor" }
$mono = Join-Path $motor "Data\MonoBleedingEdge"
$salida = "$((New-Item -ItemType Directory -Force "$proyecto\Temp\Pruebas").FullName)\PruebasMonteHua.exe"
& "$mono\bin\mono.exe" "$mono\lib\mono\4.5\csc.exe" -nologo "-out:$salida" "$proyecto\Assets\Scripts\Comun\IDaniable.cs" "$proyecto\Assets\Scripts\Nivel1\Seal.cs" "$proyecto\Assets\Scripts\Nivel1\TrainingSeal.cs" "$proyecto\Assets\Scripts\Nivel1\WaveSeal.cs" "$proyecto\Assets\Scripts\Nivel1\TwinSeal.cs" "$proyecto\Assets\Scripts\Nivel1\Dojo.cs" "$proyecto\Tests\Tests.cs"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
& "$mono\bin\mono.exe" $salida
$codigo = $LASTEXITCODE
Remove-Item $salida -ErrorAction SilentlyContinue
exit $codigo
