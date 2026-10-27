[CmdletBinding()]
param(
    [ValidateSet("EditMode", "PlayMode")]
    [string]$TestPlatform = "EditMode",
    [string]$UnityPath = $env:UNITY_EDITOR_PATH
)
$ErrorActionPreference = "Stop"
$project = Split-Path $PSScriptRoot -Parent
$versionText = Get-Content (Join-Path $project "ProjectSettings\ProjectVersion.txt") -Raw
$version = [regex]::Match($versionText, '(?m)^m_EditorVersion:\s*(\S+)').Groups[1].Value
if (-not $version) { throw "Unity version missing from ProjectVersion.txt." }
if (-not $UnityPath) {
    $UnityPath = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Unity.exe"
}
if (-not (Test-Path $UnityPath -PathType Leaf)) {
    throw "Unity $version not found at $UnityPath. Set UNITY_EDITOR_PATH to its Unity.exe path and restart the runner."
}
$installed = (Get-Item $UnityPath).VersionInfo.ProductVersion
if ($installed -notlike "$version*") { throw "Expected Unity $version; executable reports $installed." }
$out = Join-Path $project "Artifacts\Unity"
New-Item -ItemType Directory -Path $out -Force | Out-Null
$xmlPath = Join-Path $out "$TestPlatform.xml"
$logPath = Join-Path $out "$TestPlatform.log"
Remove-Item $xmlPath, $logPath -ErrorAction SilentlyContinue
@(
    "Platform=$TestPlatform"
    "Unity=$version"
    "Commit=$env:GITHUB_SHA"
    "StartedUTC=$([DateTime]::UtcNow.ToString('o'))"
) | Set-Content (Join-Path $out "$TestPlatform-environment.txt")
# Keep graphics enabled for sprite/UI coverage; test framework owns shutdown.
$arguments = '-batchmode -projectPath "{0}" -runTests -testPlatform {1} -testResults "{2}" -logFile "{3}"' -f $project, $TestPlatform, $xmlPath, $logPath
Write-Host "Running $TestPlatform with Unity $version"
$process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -PassThru
try {
    if (-not $process.WaitForExit(1500000)) {
        Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
        throw "$TestPlatform exceeded 25 minutes. Inspect the uploaded log."
    }
    $process.WaitForExit()
    $process.Refresh()
    $exitCode = $process.ExitCode
    if (Test-Path $logPath) { Get-Content $logPath -Tail 60 | Write-Host }
    if (-not (Test-Path $xmlPath)) {
        throw "$TestPlatform produced no NUnit XML (exit $exitCode). Inspect $logPath for licensing, package, or compilation errors."
    }
    [xml]$report = Get-Content $xmlPath -Raw
    $run = $report.SelectSingleNode("/test-run")
    if ($null -eq $run) { throw "Invalid NUnit report: no test-run element." }
    $total = [int]$run.GetAttribute("total")
    $passed = [int]$run.GetAttribute("passed")
    $failed = [int]$run.GetAttribute("failed")
    $skipped = [int]$run.GetAttribute("skipped")
    $result = $run.GetAttribute("result")
    $summary = "$TestPlatform : total=$total passed=$passed failed=$failed skipped=$skipped result=$result exit=$exitCode"
    Write-Host $summary
    if ($env:GITHUB_STEP_SUMMARY) { $summary | Out-File $env:GITHUB_STEP_SUMMARY -Append -Encoding utf8 }
    if ($exitCode -ne 0 -or $total -le 0 -or $passed -le 0 -or $failed -gt 0 -or $result -ne "Passed") {
        throw "$TestPlatform failed validation. See uploaded XML and log."
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue }
    $process.Dispose()
}
