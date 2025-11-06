$campaigns = 1..50 | ForEach-Object {
    @{
        name = "Campaign $_"
        description = "Test campaign number $_"
        startDate = (Get-Date).AddDays($_).ToString("yyyy-MM-dd")
        endDate = (Get-Date).AddDays($_ + 30).ToString("yyyy-MM-dd")
        budget = $_ * 1000
        status = "Draft"
    }
}

$json = ConvertTo-Json $campaigns

$token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoic3RyaW5nIiwic3ViIjoic3RyaW5nIiwiZXhwIjoxNzYyNDAzNTgwfQ.LKU_UbpKkCIeWaz3p7KYElibdzb6B1312_AMnP8Lla4"

$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

Invoke-RestMethod -Method Post -Uri "http://localhost:5072/api/campaigns/batch" -Body $json -Headers $headers