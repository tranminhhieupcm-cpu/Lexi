$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$common = @('/nologo','/codepage:65001','/r:System.Runtime.Serialization.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','Core.cs','Demo.cs','Version.cs','Update.cs')
& $csc /target:winexe /out:Lexi.exe @common Lexi.cs
if ($LASTEXITCODE -ne 0) { throw 'Compile failed' }
& $csc /out:Test.exe @common Test.cs
if ($LASTEXITCODE -ne 0) { throw 'Test compile failed' }
.\Test.exe
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
