param([Parameter(Mandatory=$true)][string]$Game,[Parameter(Mandatory=$true)][string]$Patch)
$ErrorActionPreference='Stop'
$m=(Resolve-Path (Join-Path $Game 'Beacon Pines_Data/Managed')).Path
$b=(Resolve-Path $Patch).Path
$rc=(Get-ChildItem 'C:/Program Files (x86)/Windows Kits/*/bin/*/x64/rc.exe' | Select-Object -Last 1).FullName
$refs='UnityEngine','UnityEngine.CoreModule','UnityEngine.UI','UnityEngine.UIModule','UnityEngine.TextRenderingModule','UnityEngine.TextCoreFontEngineModule','Unity.TextMeshPro' | ForEach-Object {"/reference:$m/$_.dll"}
Push-Location $PSScriptRoot
try {
 & $rc /nologo /fo jp.res jp.rc
 if($LASTEXITCODE){throw 'resource'}
 & C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /win32res:jp.res /codepage:65001 /nologo /target:library /optimize+ /out:BeaconJP.dll $refs "/reference:$b/BepInEx/core/BepInEx.dll" "/reference:$b/BepInEx/core/0Harmony.dll" JP.cs
 if($LASTEXITCODE){throw 'compile failed'}
} finally { Pop-Location }
