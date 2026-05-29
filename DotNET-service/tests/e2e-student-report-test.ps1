param(
    [string]$DotNetBaseUrl = "http://localhost:5196",
    [string]$BackendBaseUrl = "http://localhost:5007",
    [int]$StudentId = 1,
    [string]$OutputPath = ".\artifacts\student-report.pdf"
)

$ErrorActionPreference = "Stop"

function Assert-ServiceReachable {
    param(
        [string]$Url,
        [string]$ServiceName
    )

    try {
        $response = Invoke-WebRequest -Uri $Url -Method Get -UseBasicParsing -TimeoutSec 10
        return
    }
    catch {
        throw "Requirement failed: $ServiceName is not reachable at $Url. Start it first."
    }
}

Write-Host "Checking requirements..." -ForegroundColor Cyan
Assert-ServiceReachable -Url "$BackendBaseUrl/api/v1/auth/refresh" -ServiceName "Node backend"

$outputDirectory = Split-Path -Parent $OutputPath
if (-not [string]::IsNullOrWhiteSpace($outputDirectory) -and -not (Test-Path $outputDirectory)) {
    New-Item -Path $outputDirectory -ItemType Directory | Out-Null
}

$reportUrl = "$DotNetBaseUrl/api/v1/students/$StudentId/report"
Write-Host "Requesting report: $reportUrl" -ForegroundColor Cyan

try {
    $response = Invoke-WebRequest -Uri $reportUrl -Method Get -UseBasicParsing -TimeoutSec 30 -OutFile $OutputPath -PassThru
}
catch {
    if ($_.Exception.Response -and $_.Exception.Response.StatusCode.value__ -eq 404) {
        throw "E2E failed: Student with id=$StudentId not found in backend data."
    }

    if ($_.Exception.Message -match "actively refused|No connection could be made|timed out") {
        throw "Requirement failed: .NET service is not reachable at $DotNetBaseUrl. Start it first."
    }

    throw "E2E failed while requesting report endpoint: $($_.Exception.Message)"
}

if ($response.StatusCode -ne 200) {
    throw "E2E failed: expected status 200, got $($response.StatusCode)."
}

$contentType = $response.Headers["Content-Type"]
if (-not $contentType -or -not $contentType.StartsWith("application/pdf")) {
    throw "E2E failed: expected Content-Type application/pdf, got '$contentType'."
}

$pdfBytes = [System.IO.File]::ReadAllBytes($OutputPath)
if ($pdfBytes.Length -lt 5) {
    throw "E2E failed: PDF file is too small."
}

$pdfMagic = [System.Text.Encoding]::ASCII.GetString($pdfBytes[0..3])
if ($pdfMagic -ne "%PDF") {
    throw "E2E failed: response is not a valid PDF file (missing %PDF header)."
}

Write-Host "E2E passed." -ForegroundColor Green
Write-Host "Saved PDF to: $OutputPath" -ForegroundColor Green
