param(
    [Parameter(Mandatory = $true)][string]$HostName,
    [string]$UserName = "root",
    [int]$SshPort = 22,
    [string]$Package = "$PSScriptRoot\packages\com.recovered.kidsdaemon_0.2.0_iphoneos-arm.deb",
    [string]$Output = "$PSScriptRoot\..\artifacts\live"
)

$ErrorActionPreference = "Stop"
$packagePath = (Resolve-Path $Package).Path
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
$capture = Join-Path $Output $stamp
New-Item -ItemType Directory -Force $capture | Out-Null

scp -P $SshPort $packagePath "${UserName}@${HostName}:/tmp/kidsdaemon-recovered.deb"
if ($LASTEXITCODE -ne 0) { throw "Không chép được package tới thiết bị." }
ssh -p $SshPort "${UserName}@${HostName}" "dpkg -i /tmp/kidsdaemon-recovered.deb && launchctl unload /Library/LaunchDaemons/com.recovered.kidsdaemon.plist 2>/dev/null || true; launchctl load /Library/LaunchDaemons/com.recovered.kidsdaemon.plist"
if ($LASTEXITCODE -ne 0) { throw "Không khởi động được package trên thiết bị." }

python "$PSScriptRoot\..\tests\live_contract.py" --host $HostName --output "$capture\tcp_read_only.json"
python "$PSScriptRoot\..\tests\live_http_contract.py" --host $HostName --output "$capture\http"
python "$PSScriptRoot\..\tests\live_rfb_contract.py" --host $HostName --output "$capture\rfb"
ssh -p $SshPort "${UserName}@${HostName}" "tail -n 500 /var/log/kidsdaemon-recovered.log; tail -n 500 /var/log/kidsdaemon-recovered.err" | Set-Content -Encoding UTF8 "$capture\device.log"

Write-Host "Capture: $capture"
