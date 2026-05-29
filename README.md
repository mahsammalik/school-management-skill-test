# DotNET-service

This microservice exposes `GET /api/v1/students/{id}/report` and generates a PDF report using student data fetched from the Node.js backend API.

## Prerequisites

- .NET 8 SDK
- Running backend service (`http://localhost:5007`)
- Configured backend database (as defined in `seed_db`)

## Run

```bash
cd DotNET-service
dotnet restore
dotnet run
```

By default, the service reads backend credentials and URL from `appsettings.json`:

- `BackendApi:BaseUrl`
- `BackendApi:LoginEndpoint`
- `BackendApi:Username`
- `BackendApi:Password`

## Endpoint

- `GET /api/v1/students/{id}/report`
  - Returns: `application/pdf`
  - File name: `student-{id}-report.pdf`

## End-to-End Test (Requirement-Based)

This E2E test validates assignment requirements:
- backend must be running,
- .NET service must be running,
- report endpoint must call backend and return a valid PDF.

Run:

```bash
cd DotNET-service
powershell -ExecutionPolicy Bypass -File .\tests\e2e-student-report-test.ps1 -DotNetBaseUrl "http://localhost:5196" -BackendBaseUrl "http://localhost:5007" -StudentId 1
```

Expected result:
- script prints `E2E passed.`
- PDF is saved to `DotNET-service/artifacts/student-report.pdf`.
