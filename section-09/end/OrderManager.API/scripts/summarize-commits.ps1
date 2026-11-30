<#
.SYNOPSIS
    Summarizes recent git commits with Claude Code, grouped as Features / Fixes / Maintenance.
.PARAMETER Since
    Anything `git log --since` accepts. Defaults to "7 days ago".
.PARAMETER Model
    Optional model override passed to Claude Code.
#>
[CmdletBinding()]
param(
    [string]$Since = '7 days ago',
    [string]$Model
)

$ErrorActionPreference = 'Stop'

function Fail([string]$Message) {
    [Console]::Error.WriteLine("summarize-commits: $Message")
    exit 1
}

foreach ($tool in 'git', 'claude') {
    if (-not (Get-Command $tool -ErrorAction SilentlyContinue)) { Fail "'$tool' was not found on PATH." }
}

# Collect commits from the repo that contains this script.
$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    $commits = & git log --since="$Since" --no-merges --pretty=format:'%h %s'
    if ($LASTEXITCODE -ne 0) { Fail "git log failed with exit code $LASTEXITCODE." }
}
finally {
    Pop-Location
}

$commits = @($commits | Where-Object { $_ -and $_.Trim() })
if ($commits.Count -eq 0) {
    Write-Output "No commits found since '$Since'."
    exit 0
}

# No double quotes in the prompt: Windows PowerShell 5.1 mangles them in native args.
$prompt = 'The commit list is on stdin, one line per commit as: hash subject. ' +
          'Write a short Markdown summary of the changes, grouped under exactly these headings: ' +
          '## Features, ## Fixes, ## Maintenance. Keep each bullet to one line. ' +
          'If a group has no commits, write None. Output only the Markdown.'

# Windows PowerShell 5.1 drops empty-string native args; '""' is how to pass one there.
$emptyArg = if ($PSVersionTable.PSVersion.Major -ge 7) { '' } else { '""' }

$claudeArgs = @(
    '-p', $prompt,
    '--safe-mode',
    '--tools', $emptyArg,
    '--max-turns', '1',
    '--max-budget-usd', '0.50',
    '--output-format', 'json'
)
if ($Model) { $claudeArgs += @('--model', $Model) }

# Send UTF-8 (no BOM) on stdin.
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)

$raw = $commits | & claude @claudeArgs
if ($LASTEXITCODE -ne 0 -and -not $raw) { Fail "claude failed with exit code $LASTEXITCODE." }

try {
    $envelope = ($raw -join "`n") | ConvertFrom-Json
}
catch {
    Fail "claude did not return valid JSON (exit code $LASTEXITCODE): $raw"
}

if ($envelope.subtype -like 'error*' -or $envelope.is_error) {
    $errors = @($envelope.errors)
    if ($errors.Count -eq 0 -or -not $errors[0]) { $errors = @($envelope.result) }
    [Console]::Error.WriteLine("summarize-commits: claude reported '$($envelope.subtype)':")
    $errors | ForEach-Object { [Console]::Error.WriteLine("  $_") }
    exit 1
}

if (-not $envelope.result) { Fail 'claude returned no result.' }

Write-Output $envelope.result
