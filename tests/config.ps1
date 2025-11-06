$baseUrl = "http://localhost:5072"
$token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoic3RyaW5nIiwic3ViIjoic3RyaW5nIiwiZXhwIjoxNzYyNDAzNTgwfQ.LKU_UbpKkCIeWaz3p7KYElibdzb6B1312_AMnP8Lla4"

$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

# Helper function to format output
function Format-Response {
    param($Response)
    $Response | ConvertTo-Json -Depth 10
}