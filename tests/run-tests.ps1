$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$projectDir = Join-Path $root "HouseAgentSystem"
$buildDir = Join-Path $PSScriptRoot ".build"
if (Test-Path $buildDir) { Remove-Item -Recurse -Force $buildDir }
New-Item -ItemType Directory -Force -Path $buildDir | Out-Null

$sqlLocalDb = "C:\Program Files\Microsoft SQL Server\170\Tools\Binn\SqlLocalDB.exe"
if (Test-Path $sqlLocalDb) { & $sqlLocalDb start MSSQLLocalDB | Out-Null }

$csc = "C:\Program Files\dotnet\sdk\10.0.401\Roslyn\bincore\csc.dll"
if (-not (Test-Path $csc)) {
    $csc = Get-ChildItem "C:\Program Files\dotnet\sdk" -Directory | Sort-Object Name -Descending | ForEach-Object { Join-Path $_.FullName "Roslyn\bincore\csc.dll" } | Where-Object { Test-Path $_ } | Select-Object -First 1
}
if (-not $csc -or -not (Test-Path $csc)) { throw "Roslyn csc.dll not found" }

$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$frameworkRefs = @("mscorlib.dll", "System.dll", "System.Configuration.dll", "System.Core.dll", "System.Data.dll", "System.Data.DataSetExtensions.dll", "System.Drawing.dll", "System.Windows.Forms.dll", "System.Xml.dll", "System.Xml.Linq.dll", "Microsoft.CSharp.dll", "Microsoft.VisualBasic.dll", "System.Deployment.dll", "System.Net.Http.dll") | ForEach-Object { "-r:" + (Join-Path $fw $_) }

$sources = Get-ChildItem -Path $projectDir -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch "\\obj\\" -and $_.FullName -notmatch "\\bin\\" } | ForEach-Object { $_.FullName }
$appExe = Join-Path $buildDir "HouseAgentSystem.exe"
$appArgs = @($csc, "-nologo", "-nostdlib", "-langversion:7.3", "-target:exe", "-out:$appExe") + $frameworkRefs + $sources
Write-Host "Building HouseAgentSystem..."
$appOutput = & dotnet @appArgs 2>&1
if ($LASTEXITCODE -ne 0) { $appOutput | ForEach-Object { Write-Host $_ }; throw "HouseAgentSystem build failed" }

$testExe = Join-Path $buildDir "HouseAgentSystem.Tests.exe"
$testArgs = @($csc, "-nologo", "-nostdlib", "-langversion:7.3", "-target:exe", "-out:$testExe", ("-r:" + $appExe)) + $frameworkRefs + @((Join-Path $PSScriptRoot "HouseAgentSystem.Tests.cs"))
Write-Host "Building tests..."
$testOutput = & dotnet @testArgs 2>&1
if ($LASTEXITCODE -ne 0) { $testOutput | ForEach-Object { Write-Host $_ }; throw "Tests build failed" }

Write-Host "Running tests..."
& $testExe
exit $LASTEXITCODE