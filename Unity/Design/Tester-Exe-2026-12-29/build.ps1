# build.ps1 <tester zip> <out.exe>: compiles Unpacker.cs with Windows' own compiler and lays the zip behind it.
param([Parameter(Mandatory)][string]$zip,[Parameter(Mandatory)][string]$out)
$ErrorActionPreference='Stop';$here=Split-Path $MyInvocation.MyCommand.Path;$stub=Join-Path $env:TEMP ('unpacker-'+[guid]::NewGuid().ToString('N')+'.exe')
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /platform:anycpu /optimize+ "/win32manifest:$here\app.manifest" "/out:$stub" /r:System.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll,System.IO.Compression.dll "$here\Unpacker.cs"
if($LASTEXITCODE -ne 0){throw 'did not compile'}
$o=[IO.File]::Create($out);try{foreach($f in $stub,$zip){$i=[IO.File]::OpenRead($f);$i.CopyTo($o);$i.Dispose()}$n=[BitConverter]::GetBytes([long](Get-Item -LiteralPath $zip).Length);$o.Write($n,0,8);$m=[Text.Encoding]::ASCII.GetBytes('PRPACK01');$o.Write($m,0,8)}finally{$o.Dispose()}
Remove-Item -LiteralPath $stub
'{0:N1} MB' -f ((Get-Item -LiteralPath $out).Length/1MB)
