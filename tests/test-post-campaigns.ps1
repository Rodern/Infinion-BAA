# Import common configuration
. $PSScriptRoot\config.ps1

Write-Host "Testing POST endpoints..." -ForegroundColor Cyan

# Test 1: Create a single campaign
Write-Host "`nTest 1: Creating a single campaign..." -ForegroundColor Yellow
$campaign = @{
    name = "Test Single Campaign"
    description = "Created via PowerShell test script"
    startDate = (Get-Date).ToString("yyyy-MM-dd")
    endDate = (Get-Date).AddDays(30).ToString("yyyy-MM-dd")
    budget = 5000
    status = "Draft"
}

$response = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/campaigns" -Headers $headers -Body ($campaign | ConvertTo-Json)
Write-Host "Created campaign:"
Format-Response $response

# Test 2: Create multiple campaigns in batch
Write-Host "`nTest 2: Creating multiple campaigns in batch..." -ForegroundColor Yellow
$campaigns = 1..3 | ForEach-Object {
    @{
        name = "Batch Test Campaign $_"
        description = "Created in batch via PowerShell"
        startDate = (Get-Date).AddDays($_).ToString("yyyy-MM-dd")
        endDate = (Get-Date).AddDays($_ + 30).ToString("yyyy-MM-dd")
        budget = $_ * 2000
        status = "Draft"
    }
}

$response = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/campaigns/batch" -Headers $headers -Body ($campaigns | ConvertTo-Json)
Write-Host "Batch creation results:"
Format-Response $response

# Test 3: Try to create an invalid campaign (missing required fields)
Write-Host "`nTest 3: Testing validation with invalid campaign..." -ForegroundColor Yellow
$invalidCampaign = @{
    name = ""  # Empty name should fail validation
    budget = -100  # Negative budget should fail validation
}

try {
    $response = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/campaigns" -Headers $headers -Body ($invalidCampaign | ConvertTo-Json)
} catch {
    Write-Host "Expected validation error received:" -ForegroundColor Green
    Write-Host $_.Exception.Response.StatusCode
    Write-Host $_.ErrorDetails.Message
}