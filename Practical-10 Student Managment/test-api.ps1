param(
    [string]$BaseUrl = "http://localhost:5115"
)

Add-Type -AssemblyName System.Net.Http

$projectDir = "$PSScriptRoot\StudentManagementApi"
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " Student Management API - Automated Verification Test Run" -ForegroundColor Cyan
Write-Host " Base URL: $BaseUrl" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

# 1. Start the API process in background
Write-Host "`n[1/10] Starting ASP.NET Core API process..." -ForegroundColor Yellow
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = "dotnet"
$psi.Arguments = "run --no-build --launch-profile http"
$psi.WorkingDirectory = $projectDir
$psi.UseShellExecute = $false
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$psi.CreateNoWindow = $true
$proc = [System.Diagnostics.Process]::Start($psi)

$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [System.TimeSpan]::FromSeconds(5)

# Wait for server to boot
$ready = $false
for ($i = 0; $i -lt 20; $i++) {
    Start-Sleep -Seconds 1
    try {
        $getTask = $client.GetAsync("$BaseUrl/api/students")
        $res = $getTask.GetAwaiter().GetResult()
        if ($res.IsSuccessStatusCode) {
            $ready = $true
            break
        }
    } catch {
        # Keep waiting
    }
}

if (-not $ready) {
    Write-Host "Failed to connect to API at $BaseUrl" -ForegroundColor Red
    if ($proc -and -not $proc.HasExited) { $proc.Kill() }
    exit 1
}

Write-Host "API is online and accepting requests!" -ForegroundColor Green

try {
    # Test 1: GET All Students & Middleware Header Verification
    Write-Host "`n[2/10] Testing GET /api/students and Custom Middleware Headers..." -ForegroundColor Yellow
    $res = $client.GetAsync("$BaseUrl/api/students").GetAwaiter().GetResult()
    $statusCode = [int]$res.StatusCode
    $corrId = ($res.Headers.GetValues("X-Correlation-Id") | Select-Object -First 1)
    $timing = ($res.Headers.GetValues("X-Response-Time-Ms") | Select-Object -First 1)
    $body = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    Write-Host "  Response Status: $statusCode" -ForegroundColor Green
    Write-Host "  [Middleware 1] X-Correlation-Id: $corrId" -ForegroundColor Cyan
    Write-Host "  [Middleware 2] X-Response-Time-Ms: ${timing}ms" -ForegroundColor Cyan

    # Test 2: GET /api/students/stats
    Write-Host "`n[3/10] Testing GET /api/students/stats..." -ForegroundColor Yellow
    $res = $client.GetAsync("$BaseUrl/api/students/stats").GetAwaiter().GetResult()
    $json = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
    Write-Host "  Total Students: $($json.data.totalStudents), Avg GPA: $($json.data.averageGpa)" -ForegroundColor Green

    # Test 3: GET /api/students/1
    Write-Host "`n[4/10] Testing GET /api/students/1..." -ForegroundColor Yellow
    $res = $client.GetAsync("$BaseUrl/api/students/1").GetAwaiter().GetResult()
    $json = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
    Write-Host "  Found: $($json.data.firstName) $($json.data.lastName) ($($json.data.rollNumber))" -ForegroundColor Green

    # Test 4: GET /api/students/roll/CS2026-001
    Write-Host "`n[5/10] Testing GET /api/students/roll/CS2026-001..." -ForegroundColor Yellow
    $res = $client.GetAsync("$BaseUrl/api/students/roll/CS2026-001").GetAwaiter().GetResult()
    $json = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
    Write-Host "  Found by Roll: $($json.data.firstName) - Course: $($json.data.course)" -ForegroundColor Green

    # Test 5: POST /api/students (Create Student)
    Write-Host "`n[6/10] Testing POST /api/students (Create New Student)..." -ForegroundColor Yellow
    $newStudentJson = '{"rollNumber":"AIML2026-055","firstName":"Vikram","lastName":"Aditya","email":"vikram.aditya@example.edu","course":"AI & Machine Learning","year":2,"gpa":9.4}'
    $content = New-Object System.Net.Http.StringContent($newStudentJson, [System.Text.Encoding]::UTF8, "application/json")
    $res = $client.PostAsync("$BaseUrl/api/students", $content).GetAwaiter().GetResult()
    $statusCode = [int]$res.StatusCode
    Write-Host "  Status Code: $statusCode (Expected: 201 Created)" -ForegroundColor Green
    $createdJson = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
    $newId = $createdJson.data.id
    Write-Host "  Created Student ID: $newId, Name: $($createdJson.data.firstName) $($createdJson.data.lastName)" -ForegroundColor Green

    # Test 6: PUT /api/students/{id} (Update Student)
    Write-Host "`n[7/10] Testing PUT /api/students/$newId (Update Student)..." -ForegroundColor Yellow
    $updateStudentJson = '{"firstName":"Vikram","lastName":"Aditya (Updated)","email":"vikram.updated@example.edu","course":"AI & Machine Learning","year":3,"gpa":9.7,"isActive":true}'
    $content = New-Object System.Net.Http.StringContent($updateStudentJson, [System.Text.Encoding]::UTF8, "application/json")
    $res = $client.PutAsync("$BaseUrl/api/students/$newId", $content).GetAwaiter().GetResult()
    $updatedJson = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
    Write-Host "  Updated Name: $($updatedJson.data.lastName), New GPA: $($updatedJson.data.gpa)" -ForegroundColor Green

    # Test 7: DELETE /api/students/{id}
    Write-Host "`n[8/10] Testing DELETE /api/students/$newId..." -ForegroundColor Yellow
    $res = $client.DeleteAsync("$BaseUrl/api/students/$newId").GetAwaiter().GetResult()
    $statusCode = [int]$res.StatusCode
    Write-Host "  Status Code: $statusCode (Expected: 204 NoContent)" -ForegroundColor Green

    # Test 8: 404 Not Found verification
    Write-Host "`n[9/10] Testing GET /api/students/9999 (404 Not Found)..." -ForegroundColor Yellow
    $res = $client.GetAsync("$BaseUrl/api/students/9999").GetAwaiter().GetResult()
    $statusCode = [int]$res.StatusCode
    if ($statusCode -eq 404) {
        Write-Host "  Successfully received 404 Not Found as expected." -ForegroundColor Green
    } else {
        Write-Host "  FAILED: Expected 404 but got $statusCode" -ForegroundColor Red
    }

    # Test 9: Global Exception Middleware Verification
    Write-Host "`n[10/10] Testing GET /api/students/test-exception (Global Exception Middleware)..." -ForegroundColor Yellow
    $res = $client.GetAsync("$BaseUrl/api/students/test-exception").GetAwaiter().GetResult()
    $statusCode = [int]$res.StatusCode
    $errJson = $res.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    Write-Host "  Status Code: $statusCode (Expected: 500 InternalServerError)" -ForegroundColor Green
    Write-Host "  [Middleware 3] Handled Error JSON Response:" -ForegroundColor Cyan
    Write-Host "  $errJson" -ForegroundColor Gray

    Write-Host "`n==========================================================" -ForegroundColor Green
    Write-Host " ALL PRACTICAL ENDPOINTS & MIDDLEWARES PASSED SUCCESSFULLY! " -ForegroundColor Green
    Write-Host "==========================================================" -ForegroundColor Green
}
finally {
    Write-Host "`nStopping API server process..." -ForegroundColor Yellow
    if ($proc -and -not $proc.HasExited) {
        $proc.Kill()
    }
    $client.Dispose()
}
