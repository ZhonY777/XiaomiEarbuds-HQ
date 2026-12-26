param([Parameter(Mandatory=$true)][string]$OriginalExe)
$ErrorActionPreference='Stop'
$src=(Resolve-Path -LiteralPath $OriginalExe).Path
New-Item -ItemType Directory -Force "$PSScriptRoot/build" | Out-Null
Push-Location "$PSScriptRoot/build"
try {
    Copy-Item -LiteralPath $src -Destination original.exe -Force
    node ..\localize.cjs
    if ($LASTEXITCODE) {throw 'Localization failed'}
    & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:XiaomiEarbuds-HQ.exe /win32icon:..\icon.ico /resource:zh.exe,Earbuds /resource:..\LICENSE,LICENSE ..\HQ.cs
    if ($LASTEXITCODE) {throw 'Build failed'}
    Get-FileHash XiaomiEarbuds-HQ.exe
} finally {Pop-Location}

