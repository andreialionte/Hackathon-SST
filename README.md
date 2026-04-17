# Listings API - Task 1

A RESTful API for searching and retrieving real estate listings with advanced filtering capabilities. Built with .NET 9, Entity Framework Core, and PostgreSQL.

## Prerequisites

- Docker & Docker Compose
- .NET 9 SDK (for local development)
- PostgreSQL 16 (included in Docker setup)

## Quick Start

### Option 1: Docker Compose (Recommended)

1. **Start the services:**
   ```bash
   docker-compose up --build
   ```

   This will:
   - Pull and start PostgreSQL 16
   - Import the 1k listings dataset automatically
   - Build and start the API service on port 5000

2. **Verify the API is running:**
   ```bash
   curl http://localhost:5000/api/health
   ```

3. **Access the API documentation:**
   - OpenAPI docs: http://localhost:5000/docs

### Option 2: Local Development

1. **Start PostgreSQL only:**
   ```bash
   docker-compose up postgres
   ```

2. **Import the dataset:**
   ```bash
   psql -h localhost -U hackathon_user -d listings_db -f HackatonStoneSoupTech_BE/Dataset/dump_1k.postgres.sql
   # Password: hackathon_password
   ```

3. **Run the API:**
   ```bash
   cd HackatonStoneSoupTech_BE
   dotnet run
   ```

## Database Configuration

**Connection Details:**
- Host: `localhost` (or `postgres` in Docker)
- Port: `5432`
- Database: `listings_db`
- Username: `hackathon_user`
- Password: `hackathon_password`

**Schema:**
The SQL dump creates a `listings` table with the following structure:

```sql
CREATE TABLE listings (
    id TEXT PRIMARY KEY,
    title TEXT NOT NULL,
    description TEXT NOT NULL,
    rooms INTEGER NOT NULL,
    area_sqm DOUBLE PRECISION NOT NULL,
    price DOUBLE PRECISION NOT NULL,
    listing_type TEXT NOT NULL,
    tags TEXT NOT NULL,
    lat DOUBLE PRECISION NOT NULL,
    lon DOUBLE PRECISION NOT NULL,
    floor INTEGER NOT NULL
);
```

## API Endpoints

### 1. Health Check
**GET** `/api/health`

Returns the API health status.

**Response (200):**
```json
{
  "status": "ok"
}
```

### 2. List Listings (with filters)
**GET** `/api/listings`

Returns a list of listings matching the filter criteria, sorted by ID.

**Query Parameters:**

| Parameter | Type | Description | Default | Range |
|-----------|------|-------------|---------|-------|
| `minRooms` | int | Minimum rooms | - | - |
| `maxRooms` | int | Maximum rooms | - | - |
| `minPrice` | double | Minimum price | - | - |
| `maxPrice` | double | Maximum price | - | - |
| `listingType` | string | Listing type filter | - | "sale" or "rent" |
| `minArea` | double | Minimum area in sqm | - | - |
| `maxArea` | double | Maximum area in sqm | - | - |
| `minFloor` | int | Minimum floor number | - | - |
| `maxFloor` | int | Maximum floor number | - | - |
| `tags` | string | Comma-separated tags (AND semantics) | - | - |
| `minLat` | double | Minimum latitude (bbox) | - | - |
| `maxLat` | double | Maximum latitude (bbox) | - | - |
| `minLon` | double | Minimum longitude (bbox) | - | - |
| `maxLon` | double | Maximum longitude (bbox) | - | - |
| `limit` | int | Results per page | 100 | 1-500 |

**Response (200):**
```json
[
  {
    "id": "0009abff-42bd-be68-5417-8c7e61e6a2f9",
    "rooms": 3,
    "areaSqm": 70.94,
    "price": 1000.0,
    "listingType": "rent",
    "tags": "[\"furnished\", \"high_ceiling\", \"quiet\", \"renovated\"]",
    "lat": 46.62772,
    "lon": 27.351249,
    "floor": 10
  }
]
```

**Example Requests:**
```bash
# Get first 10 3-room rentals
curl "http://localhost:5000/api/listings?minRooms=3&maxRooms=3&listingType=rent&limit=10"

# Find properties in a geographic bounding box
curl "http://localhost:5000/api/listings?minLat=44&maxLat=47&minLon=20&maxLon=28&limit=50"

# Get furnished apartments with specific tags (AND semantics)
curl "http://localhost:5000/api/listings?tags=furnished,renovated&limit=20"

# Find properties by price range and area
curl "http://localhost:5000/api/listings?minPrice=50000&maxPrice=100000&minArea=70&maxArea=150"
```

### 3. Get Single Listing Details
**GET** `/api/listings/{listingId}`

Returns full details for a specific listing.

**Response (200):**
```json
{
  "id": "0009abff-42bd-be68-5417-8c7e61e6a2f9",
  "title": "Quiet 3-room studio for rent",
  "description": "Excellent natural light...",
  "rooms": 3,
  "areaSqm": 70.94,
  "price": 1000.0,
  "listingType": "rent",
  "tags": "[\"furnished\", \"high_ceiling\", \"quiet\", \"renovated\"]",
  "lat": 46.62772,
  "lon": 27.351249,
  "floor": 10
}
```

**Response (404):**
```json
{
  "error": "Listing not found"
}
```

## Implementation Details

### Architecture
- **Framework:** ASP.NET Core 9.0
- **ORM:** Entity Framework Core 9.0.4
- **Database:** PostgreSQL 16
- **Provider:** Npgsql.EntityFrameworkCore.PostgreSQL

### Key Features
- ✅ Filtered listing search with 14+ filter parameters
- ✅ Bounding box (lat/lon) filtering for geographic searches
- ✅ Tag-based filtering with AND semantics
- ✅ Pagination support (configurable limit 1-500)
- ✅ Results sorted by ID
- ✅ Comprehensive error handling
- ✅ Docker containerization with auto-import
- ✅ OpenAPI documentation with Scalar UI

### Query Optimization
- Uses `IQueryable` to compose filters at the database level
- Only selected fields returned in list responses (excludes title/description)
- Indexes on common filter fields recommended for production use

## Trade-offs and Limitations

### Trade-offs
1. **String-based Tags Storage:** Tags are stored as JSON strings in the database. For better queryability in production, consider:
   - Creating a separate `listing_tags` junction table
   - Using PostgreSQL's native JSON/JSONB columns with GIN indexes
   
2. **Synchronous API:** Currently using synchronous database operations. For high-throughput scenarios:
   - Already implemented async/await throughout
   - Consider adding caching (Redis) for frequently accessed listings
   
3. **Limit on Results:** Maximum 500 results per request prevents memory exhaustion but may require pagination implementation for clients needing full result sets.

### Known Limitations
1. **No Caching:** Every request hits the database. For production, implement Redis caching.
2. **No Rate Limiting:** No protection against abuse. Add rate limiting middleware in production.
3. **No Authentication:** API is fully public. Implement auth as needed.
4. **Geographic Queries:** Using bounding boxes instead of true geospatial queries (PostGIS). For complex geo-queries, consider PostGIS extension.
5. **Tags AND Semantics:** Requires checking string containment for each tag, which isn't optimal for large tag lists.

### Recommendations for Production
- Add database indexes on frequently filtered columns (rooms, price, listing_type, area_sqm, lat, lon)
- Implement result caching with Redis
- Add query request logging/monitoring
- Create dedicated read replicas for scaling
- Implement geographic indexing with PostGIS for better location queries
- Consider partitioning the listings table if it grows beyond 10M+ records

## Testing

### Manual Testing Examples

**Health Check:**
```bash
curl http://localhost:5000/api/health
```

**Get all rentals sorted by ID (first 100):**
```bash
curl "http://localhost:5000/api/listings?listingType=rent"
```

**Find 3-room apartments for sale in a specific area:**
```bash
curl "http://localhost:5000/api/listings?minRooms=3&maxRooms=3&listingType=sale&minPrice=50000&maxPrice=150000&limit=20"
```

**Get properties with multiple tags:**
```bash
curl "http://localhost:5000/api/listings?tags=furnished,parking,renovated&limit=10"
```

**Get a specific listing details:**
```bash
curl "http://localhost:5000/api/listings/0009abff-42bd-be68-5417-8c7e61e6a2f9"
```

## Project Structure

```
HackatonStoneSoupTech_BE/
├── Controllers/
│   ├── ListingsController.cs      # API endpoints
│   └── WeatherForecastController.cs
├── DataLayer/
│   └── DataContext.cs              # EF Core DbContext
├── Models/
│   ├── Listing.cs                  # Domain model
│   └── ListingSummary.cs           # DTO for list responses
├── Dataset/
│   └── dump_1k.postgres.sql        # 1000 listings dataset
├── appsettings.json                # Connection strings & config
├── Program.cs                      # DI & middleware setup
└── HackatonStoneSoupTech_BE.csproj

compose.yaml                        # Docker Compose configuration
```

## Troubleshooting

**Issue:** "Connection refused" when starting API locally
- Ensure PostgreSQL is running on port 5432
- Check connection string in `appsettings.json`

**Issue:** Database not populated with data
- Verify the SQL dump file exists at `HackatonStoneSoupTech_BE/Dataset/dump_1k.postgres.sql`
- In Docker, check: `docker-compose logs postgres`
- Manually import: `psql -h localhost -U hackathon_user -d listings_db < dump_1k.postgres.sql`

**Issue:** API returns 500 error on queries
- Check application logs for detailed error messages
- Verify PostgreSQL connection string
- Ensure database and tables exist: `\dt` in psql

## License

Hackathon Project - 2026

