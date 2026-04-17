# Test the Listings API endpoints

Write-Host "===== Testing Listings API =====" -ForegroundColor Green

# Test 1: Health Check
Write-Host "`n1. Testing GET /api/health" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/health" -Method Get
    Write-Host "Response: $(ConvertTo-Json $response)" -ForegroundColor Green
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

# Test 2: Get all listings (first 10)
Write-Host "`n2. Testing GET /api/listings (limit=10)" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/listings?limit=10" -Method Get
    Write-Host "Found $($response.Count) listings" -ForegroundColor Green
    Write-Host "First listing: $(ConvertTo-Json $response[0])" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

# Test 3: Filter by listing type (rent)
Write-Host "`n3. Testing GET /api/listings?listingType=rent&limit=5" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/listings?listingType=rent&limit=5" -Method Get
    Write-Host "Found $($response.Count) rental listings" -ForegroundColor Green
    if ($response.Count -gt 0) {
        Write-Host "Sample: $($response[0].title)" -ForegroundColor Cyan
    }
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

# Test 4: Filter by rooms and price
Write-Host "`n4. Testing GET /api/listings?minRooms=3&maxRooms=3&minPrice=50000&maxPrice=150000&limit=5" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/listings?minRooms=3&maxRooms=3&minPrice=50000&maxPrice=150000&limit=5" -Method Get
    Write-Host "Found $($response.Count) 3-room properties in price range" -ForegroundColor Green
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

# Test 5: Geographic bounding box
Write-Host "`n5. Testing GET /api/listings?minLat=44&maxLat=47&minLon=20&maxLon=28&limit=5" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/listings?minLat=44&maxLat=47&minLon=20&maxLon=28&limit=5" -Method Get
    Write-Host "Found $($response.Count) listings in geographic area" -ForegroundColor Green
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

# Test 6: Get specific listing by ID
Write-Host "`n6. Testing GET /api/listings/{id}" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/listings/0009abff-42bd-be68-5417-8c7e61e6a2f9" -Method Get
    Write-Host "Found listing: $($response.title)" -ForegroundColor Green
    Write-Host "Full response: $(ConvertTo-Json $response)" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

# Test 7: Filter by tags
Write-Host "`n7. Testing GET /api/listings?tags=furnished,renovated&limit=5" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/listings?tags=furnished,renovated&limit=5" -Method Get
    Write-Host "Found $($response.Count) listings with furnished AND renovated tags" -ForegroundColor Green
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

Write-Host "`n===== Test Complete =====" -ForegroundColor Green

