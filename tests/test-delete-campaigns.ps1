# Import common configuration
. $PSScriptRoot\config.ps1

Write-Host "Testing DELETE endpoint..." -ForegroundColor Cyan

# First create a campaign to delete
Write-Host "`nCreating a test campaign to delete..." -ForegroundColor Yellow
$campaign = @{
    name = "Campaign To Delete"
    description = "This campaign will be deleted"
    startDate = (Get-Date).ToString("yyyy-MM-dd")
    endDate = (Get-Date).AddDays(30).ToString("yyyy-MM-dd")
    budget = 5000
    status = "Draft"
}

$created = Invoke-RestMethod -Method Post -Uri "$baseUrl/api/campaigns" -Headers $headers -Body ($campaign | ConvertTo-Json)
Write-Host "Created test campaign:"
Format-Response $created

# Test 1: Delete the campaign
Write-Host "`nTest 1: Deleting the campaign..." -ForegroundColor Yellow
Invoke-RestMethod -Method Delete -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers
Write-Host "Campaign deleted successfully" -ForegroundColor Green

# Test 2: Verify the campaign is no longer accessible
Write-Host "`nTest 2: Verifying campaign is deleted..." -ForegroundColor Yellow
try {
    $deleted = Invoke-RestMethod -Method Get -Uri "$baseUrl/api/campaigns/$($created.id)" -Headers $headers
    Write-Host "ERROR: Campaign still accessible after deletion!" -ForegroundColor Red
    Format-Response $deleted
} catch {
    if ($_.Exception.Response.StatusCode -eq 404) {
        Write-Host "Success: Campaign not found (404) as expected" -ForegroundColor Green
    } else {
        Write-Host "Unexpected error:" -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}

# Test 3: Try to delete non-existent campaign
Write-Host "`nTest 3: Testing deletion of non-existent campaign..." -ForegroundColor Yellow
try {
    Invoke-RestMethod -Method Delete -Uri "$baseUrl/api/campaigns/00000000-0000-0000-0000-000000000000" -Headers $headers
} catch {
    if ($_.Exception.Response.StatusCode -eq 404) {
        Write-Host "Success: Not Found (404) response as expected" -ForegroundColor Green
    } else {
        Write-Host "Unexpected error:" -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}