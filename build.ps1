$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
& "$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:port-crest.ico /resource:index.html,hub.html /reference:System.Windows.Forms.dll /out:Assassins-Creed-VR-Port-Hub.exe PortHub.cs HubVersion.cs
if($LASTEXITCODE){throw 'Hub compilation failed'}
