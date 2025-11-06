# Import common configuration
. $PSScriptRoot\config.ps1

Write-Host "Testing Authentication endpoints..." -ForegroundColor Cyan

# Test 1: Successful login
Write-Host "`nTest 1: Testing successful login..." -ForegroundColor Yellow
$loginRequest = @{
    username = "test"
    password = "test123"
}

try {
    $response = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/auth/login" -ContentType "application/json" -Body ($loginRequest | ConvertTo-Json)
    Write-Host "Login successful! Token received:" -ForegroundColor Green
    Write-Host $response.access_token

    # Verify token works by making an authenticated request
    Write-Host "`nVerifying token with a test request..." -ForegroundColor Yellow
    $testHeaders = @{
        "Authorization" = "Bearer $($response.access_token)"
        "Content-Type" = "application/json"
    }
    $testResponse = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns" -Headers $testHeaders
    Write-Host "Token verification successful! Able to access protected endpoint." -ForegroundColor Green
} catch {
    Write-Host "Error during login:" -ForegroundColor Red
    Write-Host $_.Exception.Message
}

# Test 2: Invalid credentials
Write-Host "`nTest 2: Testing invalid credentials..." -ForegroundColor Yellow
$invalidLogin = @{
    username = ""
    password = ""
}

try {
    $response = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/auth/login" -ContentType "application/json" -Body ($invalidLogin | ConvertTo-Json)
    Write-Host "ERROR: Login should have failed!" -ForegroundColor Red
} catch {
    if ($_.Exception.Response.StatusCode -eq 400) {
        Write-Host "Success: Bad Request (400) response as expected for invalid credentials" -ForegroundColor Green
    } else {
        Write-Host "Unexpected error:" -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}

# Test 3: Missing credentials
Write-Host "`nTest 3: Testing missing credentials..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/auth/login" -ContentType "application/json"
    Write-Host "ERROR: Login should have failed!" -ForegroundColor Red
} catch {
    if ($_.Exception.Response.StatusCode -eq 400) {
        Write-Host "Success: Bad Request (400) response as expected for missing body" -ForegroundColor Green
    } else {
        Write-Host "Unexpected error:" -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}

# Test 4: Invalid token
Write-Host "`nTest 4: Testing invalid token..." -ForegroundColor Yellow
$invalidTokenHeaders = @{
    "Authorization" = "Bearer invalidtoken123"
    "Content-Type" = "application/json"
}

try {
    $response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns" -Headers $invalidTokenHeaders
    Write-Host "ERROR: Request should have failed!" -ForegroundColor Red
} catch {
    if ($_.Exception.Response.StatusCode -eq 401) {
        Write-Host "Success: Unauthorized (401) response as expected for invalid token" -ForegroundColor Green
    } else {
        Write-Host "Unexpected error:" -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}

# Test 5: Missing token
Write-Host "`nTest 5: Testing missing token..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns"
    Write-Host "ERROR: Request should have failed!" -ForegroundColor Red
} catch {
    if ($_.Exception.Response.StatusCode -eq 401) {
        Write-Host "Success: Unauthorized (401) response as expected for missing token" -ForegroundColor Green
    } else {
        Write-Host "Unexpected error:" -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}