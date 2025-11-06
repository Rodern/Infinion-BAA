# Set error action preference to continue so all tests run
$ErrorActionPreference = "Continue"

Write-Host "Running all API endpoint tests..." -ForegroundColor Cyan
Write-Host "======================================`n"

# Run all test scripts in sequence
Write-Host "1. Testing Authentication..." -ForegroundColor Yellow
& $PSScriptRoot\test-auth.ps1
Write-Host "1. Testing GET endpoints..." -ForegroundColor Yellow
& $PSScriptRoot\test-get-campaigns.ps1

Write-Host "`n2. Testing POST endpoints..." -ForegroundColor Yellow
& $PSScriptRoot\test-post-campaigns.ps1

Write-Host "`n3. Testing PUT endpoints..." -ForegroundColor Yellow
& $PSScriptRoot\test-put-campaigns.ps1

Write-Host "`n4. Testing DELETE endpoints..." -ForegroundColor Yellow
& $PSScriptRoot\test-delete-campaigns.ps1

Write-Host "`nAll tests completed!" -ForegroundColor Cyan