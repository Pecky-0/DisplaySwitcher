param()
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (!(Test-Path $compiler)) { throw '.NET Framework C# compiler not found.' }
& $compiler /nologo /target:winexe /optimize+ "/win32icon:$PSScriptRoot\assets\DisplaySwitcher.ico" "/out:$PSScriptRoot\DisplaySwitcher.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Xml.Linq.dll "$PSScriptRoot\src\DisplayNative.cs" "$PSScriptRoot\src\DisplayApp.cs"
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$check = Start-Process -FilePath "$PSScriptRoot\DisplaySwitcher.exe" -ArgumentList '--check' -Wait -PassThru
if ($check.ExitCode -ne 0) { throw 'Read-only display check failed.' }
Write-Host 'Built DisplaySwitcher.exe; read-only display check passed.'

