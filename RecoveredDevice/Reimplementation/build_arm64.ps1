param(
    [string]$Distro = "Ubuntu-24.04"
)

$ErrorActionPreference = "Stop"
$project = (Resolve-Path $PSScriptRoot).Path
if ($project -notmatch '^([A-Za-z]):(.*)$') {
    throw "Project phải nằm trên một ổ đĩa Windows có ký tự ổ."
}
$drive = $Matches[1].ToLowerInvariant()
$relative = $Matches[2].Replace('\', '/')
$wslProject = "/mnt/$drive$relative"

$linuxBuild = "/home/codex/build/kidsdaemon-recovered"
$command = @"
set -e
rm -rf '$linuxBuild'
mkdir -p '$linuxBuild'
rsync -a --exclude=.theos --exclude=packages '$wslProject/' '$linuxBuild/'
export THEOS=/home/codex/theos
cd '$linuxBuild'
make clean package FINALPACKAGE=1 STRIP=0
mkdir -p '$wslProject/packages'
cp -f packages/*.deb '$wslProject/packages/'
"@

wsl -d $Distro -u codex -- bash -lc $command
if ($LASTEXITCODE -ne 0) {
    throw "Theos build không thành công (exit code $LASTEXITCODE)."
}

Get-ChildItem (Join-Path $project "packages\*.deb") | Select-Object FullName, Length, LastWriteTime
