$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$common = @('/nologo','/codepage:65001','/r:System.Runtime.Serialization.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:Microsoft.CSharp.dll','Scheduler.cs','Core.cs','Demo.cs','Version.cs','Update.cs')
& $csc /target:winexe /out:Lexi.exe /resource:THIRD-PARTY-NOTICES.txt @common Lexi.cs Features.cs
if ($LASTEXITCODE -ne 0) { throw 'Compile failed' }
& $csc /out:Test.exe @common Test.cs
if ($LASTEXITCODE -ne 0) { throw 'Test compile failed' }
.\Test.exe
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
$ui = Start-Process -FilePath "$PWD\Lexi.exe" -ArgumentList '--smoke' -PassThru
if (!$ui.WaitForExit(45000)) { $ui.Kill(); throw 'UI test timed out' }
if ($ui.ExitCode -ne 0) { if (Test-Path smoke-error.txt) { Get-Content smoke-error.txt }; throw 'UI smoke test failed' }
