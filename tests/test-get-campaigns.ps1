# Import common configuration
. $PSScriptRoot\config.ps1

Write-Host "Testing GET endpoints..." -ForegroundColor Cyan

# Test 1: Get all campaigns (first page)
Write-Host "`nTest 1: Getting all campaigns (first page)..." -ForegroundColor Yellow
$response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns" -Headers $headers
Write-Host "Found $($response.Count) campaigns:"
Format-Response $response

# Test 2: Get campaigns with paging and sorting
Write-Host "`nTest 2: Getting campaigns with paging (page 2, size 10, sort by budget desc)..." -ForegroundColor Yellow
$response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns?page=2&pageSize=10&sortBy=budget&sortDir=desc" -Headers $headers
Write-Host "Page 2 results:"
Format-Response $response

# Test 3: Filter by status
Write-Host "`nTest 3: Filtering campaigns by status 'Active'..." -ForegroundColor Yellow
$response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns?status=Active" -Headers $headers
Write-Host "Active campaigns:"
Format-Response $response

# Test 4: Search by name
Write-Host "`nTest 4: Searching campaigns with name containing 'Campaign 1'..." -ForegroundColor Yellow
$response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns?name=Campaign 1" -Headers $headers
Write-Host "Matching campaigns:"
Format-Response $response

# Test 5: Get a specific campaign by ID
Write-Host "`nTest 5: Getting a specific campaign by ID..." -ForegroundColor Yellow
$firstCampaign = (Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns" -Headers $headers)[0]
$response = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns/$($firstCampaign.id)" -Headers $headers
Write-Host "Campaign details:"
Format-Response $response