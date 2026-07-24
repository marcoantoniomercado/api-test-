param(
    [Parameter()]
    [string] $ResultsDirectory = "./TestResults"
)

$report = Get-ChildItem `
    -Path $ResultsDirectory `
    -Recurse `
    -Filter "coverage.cobertura.xml" |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if ($null -eq $report) {
    throw "No se encontró coverage.cobertura.xml en $ResultsDirectory."
}

[xml] $coverage = Get-Content -LiteralPath $report.FullName
$lineRate = [double]::Parse(
    $coverage.coverage."line-rate",
    [Globalization.CultureInfo]::InvariantCulture)
$branchRate = [double]::Parse(
    $coverage.coverage."branch-rate",
    [Globalization.CultureInfo]::InvariantCulture)

Write-Host "Cobertura de líneas: $($lineRate.ToString('P2'))"
Write-Host "Cobertura de ramas: $($branchRate.ToString('P2'))"

if ($lineRate -lt 1 -or $branchRate -lt 1) {
    throw "La cobertura debe ser 100 % en líneas y ramas."
}
