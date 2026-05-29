param(
    [string]$BackendBaseUrl = "http://localhost:5007",
    [string]$DotNetBaseUrl = "http://localhost:5196",
    [int]$StudentId = 3,
    [string]$Username = "admin@school-admin.com",
    [string]$Password = "3OU4zn3q6Zh9",
    [string]$OutputPath = ".\artifacts\student-report.pdf"
)

$ErrorActionPreference = "Stop"
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession

function Write-Step($message) {
    Write-Host "`n==> $message" -ForegroundColor Cyan
}

function Assert-True($condition, $message) {
    if (-not $condition) {
        throw $message
    }
}

function Get-CookieValue($session, $name) {
    $cookie = $session.Cookies.GetCookies($BackendBaseUrl) | Where-Object { $_.Name -eq $name } | Select-Object -First 1
    return $cookie.Value
}

Write-Step "1) Backend reachable"
try {
    Invoke-WebRequest -Uri "$BackendBaseUrl/api/v1/auth/refresh" -WebSession $session -UseBasicParsing -TimeoutSec 10 | Out-Null
}
catch {
    if ($_.Exception.Message -notmatch "actively refused|No connection") {
        # expected without cookies
    }
    else {
        throw "Backend is not running at $BackendBaseUrl"
    }
}

Write-Step "2) Login to backend (JWT + CSRF cookies)"
$loginBody = @{ username = $Username; password = $Password } | ConvertTo-Json
$loginResponse = Invoke-WebRequest -Uri "$BackendBaseUrl/api/v1/auth/login" -Method POST -Body $loginBody -ContentType "application/json" -WebSession $session -UseBasicParsing -TimeoutSec 20
Assert-True ($loginResponse.StatusCode -eq 200) "Login failed with status $($loginResponse.StatusCode)"

$csrfToken = Get-CookieValue $session "csrfToken"
Assert-True (-not [string]::IsNullOrWhiteSpace($csrfToken)) "CSRF cookie missing after login"

$headers = @{ "x-csrf-token" = $csrfToken }

Write-Step "3) GET /api/v1/students (CRUD list)"
$studentsResponse = Invoke-WebRequest -Uri "$BackendBaseUrl/api/v1/students" -Headers $headers -WebSession $session -UseBasicParsing -TimeoutSec 20
Assert-True ($studentsResponse.StatusCode -eq 200) "GET /students failed"
$studentsJson = $studentsResponse.Content | ConvertFrom-Json
Assert-True ($studentsJson.students.Count -gt 0) "No students returned from backend"

Write-Step "4) GET /api/v1/students/:id (detail used by .NET service)"
$detailResponse = Invoke-WebRequest -Uri "$BackendBaseUrl/api/v1/students/$StudentId" -Headers $headers -WebSession $session -UseBasicParsing -TimeoutSec 20
Assert-True ($detailResponse.StatusCode -eq 200) "GET /students/$StudentId failed"
$student = $detailResponse.Content | ConvertFrom-Json
Assert-True ($student.id -eq $StudentId) "Student detail id mismatch"
Assert-True (-not [string]::IsNullOrWhiteSpace($student.name)) "Student detail missing name"
Assert-True (-not [string]::IsNullOrWhiteSpace($student.email)) "Student detail missing email"

Write-Step "5) .NET report endpoint returns valid PDF"
$outputDirectory = Split-Path -Parent $OutputPath
if (-not [string]::IsNullOrWhiteSpace($outputDirectory) -and -not (Test-Path $outputDirectory)) {
    New-Item -Path $outputDirectory -ItemType Directory | Out-Null
}

$reportUrl = "$DotNetBaseUrl/api/v1/students/$StudentId/report"
$reportResponse = Invoke-WebRequest -Uri $reportUrl -Method GET -UseBasicParsing -TimeoutSec 40 -OutFile $OutputPath -PassThru
Assert-True ($reportResponse.StatusCode -eq 200) ".NET report endpoint failed"
Assert-True ($reportResponse.Headers["Content-Type"].StartsWith("application/pdf")) "Expected application/pdf content type"

$pdfBytes = [System.IO.File]::ReadAllBytes($OutputPath)
Assert-True ($pdfBytes.Length -gt 100) "PDF file too small"
$pdfMagic = [System.Text.Encoding]::ASCII.GetString($pdfBytes[0..3])
Assert-True ($pdfMagic -eq "%PDF") "Invalid PDF signature"

Write-Host "`nAll assessment tests passed." -ForegroundColor Green
Write-Host "Student tested: $($student.name) (#$StudentId)" -ForegroundColor Green
Write-Host "PDF saved to: $OutputPath" -ForegroundColor Green
