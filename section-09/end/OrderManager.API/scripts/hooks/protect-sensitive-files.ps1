# PreToolUse hook (Edit|Write): blocks edits inside OrderManager.API/ExceptionHandling.
# Exit 2 = block the tool call and feed stderr back to Claude.
$ErrorActionPreference = 'Stop'

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
$filePath = $payload.tool_input.file_path
if ([string]::IsNullOrWhiteSpace($filePath)) { exit 0 }

$normalized = $filePath -replace '\\', '/'
if ($normalized -imatch '(^|/)OrderManager\.API/ExceptionHandling(/|$)') {
    [Console]::Error.WriteLine("Blocked: '$filePath' is inside OrderManager.API/ExceptionHandling, which is protected from automated edits. Make this change manually or ask the user to lift the protection.")
    exit 2
}
exit 0
