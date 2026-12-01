<#
.SYNOPSIS
    Creates a new Advent of Code 2026 day folder from the template.
.EXAMPLE
    .\new-day.ps1 1
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidateRange(1, 25)]
    [int]$Day
)

$root = $PSScriptRoot
$dayPath = Join-Path $root $Day
$template = Join-Path $root 'sample\sampleDay.cs'

if (Test-Path $dayPath) {
    Write-Host "Day $Day already exists at $dayPath"
    return
}

Write-Host "Creating Day $Day at $dayPath"
New-Item -ItemType Directory -Path $dayPath | Out-Null
New-Item -ItemType File -Path (Join-Path $dayPath 'input.txt') | Out-Null
New-Item -ItemType File -Path (Join-Path $dayPath 'inputsample.txt') | Out-Null

foreach ($part in 'pt1', 'pt2') {
    (Get-Content $template -Raw) -replace 'pt1\.cs', "$part.cs" |
        Set-Content -Path (Join-Path $dayPath "$part.cs") -NoNewline
}
