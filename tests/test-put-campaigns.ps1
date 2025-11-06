# Import common configuration
. $PSScriptRoot\config.ps1

Write-Host "Testing PUT endpoint..." -ForegroundColor Cyan

# First create a campaign to update
Write-Host "`nCreating a test campaign to update..." -ForegroundColor Yellow
$campaign = @{
    name = "Campaign To Update"
    description = "Original description"
    startDate = (Get-Date).ToString("yyyy-MM-dd")
    endDate = (Get-Date).AddDays(30).ToString("yyyy-MM-dd")
    budget = 5000
    status = "Draft"
}

$created = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/campaigns" -Headers $headers -Body ($campaign | ConvertTo-Json)
Write-Host "Created test campaign:"
Format-Response $created

# Test 1: Update all fields
Write-Host "`nTest 1: Updating all fields..." -ForegroundColor Yellow
$update = @{
    name = "Updated Campaign Name"
    description = "Updated description"
    startDate = (Get-Date).AddDays(5).ToString("yyyy-MM-dd")
    endDate = (Get-Date).AddDays(35).ToString("yyyy-MM-dd")
    budget = 7500
    status = "Active"
}

Invoke-RestMethod -Method Put -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers -Body ($update | ConvertTo-Json)
$updated = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers
Write-Host "Campaign after full update:"
Format-Response $updated

# Test 2: Partial update (only status)
Write-Host "`nTest 2: Partial update (status only)..." -ForegroundColor Yellow
$partialUpdate = @{
    status = "Completed"
}

Invoke-RestMethod -Method Put -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers -Body ($partialUpdate | ConvertTo-Json)
$updated = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers
Write-Host "Campaign after partial update:"
Format-Response $updated

# Test 3: Try to update with invalid data
Write-Host "`nTest 3: Testing validation with invalid update..." -ForegroundColor Yellow
$invalidUpdate = @{
    budget = -500  # Negative budget should fail validation
    status = "InvalidStatus"  # Invalid status should fail validation
}

try {
    Invoke-RestMethod -Method Put -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers -Body ($invalidUpdate | ConvertTo-Json)
} catch {
    Write-Host "Expected validation error received:" -ForegroundColor Green
    Write-Host $_.Exception.Response.StatusCode
    Write-Host $_.ErrorDetails.Message
}