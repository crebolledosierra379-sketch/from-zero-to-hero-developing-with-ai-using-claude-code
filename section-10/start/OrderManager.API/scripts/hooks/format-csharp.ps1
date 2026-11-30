# PostToolUse hook (Edit|Write): runs dotnet format after C# files change.
# Exit 2 = surface stderr to Claude.
$ErrorActionPreference = 'Stop'

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
$filePath = $payload.tool_input.file_path
if ([string]::IsNullOrWhiteSpace($filePath) -or $filePath -notmatch '\.cs$') { exit 0 }

$root = if ($env:CLAUDE_PROJECT_DIR) { $env:CLAUDE_PROJECT_DIR } elseif ($payload.cwd) { $payload.cwd } else { (Get-Location).Path }
Set-Location -LiteralPath $root

$output = & dotnet format OrderManager.slnx --no-restore 2>&1 | Out-String
if ($LASTEXITCODE -ne 0) {
    [Console]::Error.WriteLine("dotnet format failed (exit $LASTEXITCODE) after editing '$filePath':`n$output")
    exit 2
}
exit 0
