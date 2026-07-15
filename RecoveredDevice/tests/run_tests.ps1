$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
Push-Location $testRoot
try {
    python -m unittest discover -v
}
finally {
    Pop-Location
}
