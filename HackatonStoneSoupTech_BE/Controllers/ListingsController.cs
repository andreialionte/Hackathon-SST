using HackatonStoneSoupTech_BE.DataLayer;
using HackatonStoneSoupTech_BE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.Json;

namespace HackatonStoneSoupTech_BE.Controllers;

[ApiController]
[Route("")]
public class ListingsController : ControllerBase
{
    private readonly DataContext _context;
    private readonly ILogger<ListingsController> _logger;

    public ListingsController(DataContext context, ILogger<ListingsController> logger)
    {
        _context = context;
        _logger = logger;
    }
    
    /// Health check endpoint
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "ok" });
    }
    
    /// Get filtered listings
    [HttpGet("listings")]
    [Produces("application/json")]
    public async Task<IActionResult> GetListings(
        [FromQuery(Name = "min_rooms")] int? minRooms = null,
        [FromQuery(Name = "max_rooms")] int? maxRooms = null,
        [FromQuery(Name = "min_price")] double? minPrice = null,
        [FromQuery(Name = "max_price")] double? maxPrice = null,
        [FromQuery(Name = "listing_type")] string? listingType = null,
        [FromQuery(Name = "min_area")] double? minArea = null,
        [FromQuery(Name = "max_area")] double? maxArea = null,
        [FromQuery(Name = "min_floor")] int? minFloor = null,
        [FromQuery(Name = "max_floor")] int? maxFloor = null,
        [FromQuery] string? tags = null,
        [FromQuery(Name = "min_lat")] double? minLat = null,
        [FromQuery(Name = "max_lat")] double? maxLat = null,
        [FromQuery(Name = "min_lon")] double? minLon = null,
        [FromQuery(Name = "max_lon")] double? maxLon = null,
        [FromQuery] int limit = 100)
    {
        try
        {
            // Validate limit
            if (limit < 1 || limit > 500)
            {
                return BadRequest(new { error = "limit must be between 1 and 500" });
            }

            // Build the query
            var query = _context.Listings.AsQueryable();

            // Apply filters
            if (minRooms.HasValue)
                query = query.Where(l => l.Rooms >= minRooms.Value);

            if (maxRooms.HasValue)
                query = query.Where(l => l.Rooms <= maxRooms.Value);

            if (minPrice.HasValue)
                query = query.Where(l => l.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(l => l.Price <= maxPrice.Value);

            if (!string.IsNullOrEmpty(listingType))
                query = query.Where(l => l.ListingType == listingType.ToLower());

            if (minArea.HasValue)
                query = query.Where(l => l.AreaSqm >= minArea.Value);

            if (maxArea.HasValue)
                query = query.Where(l => l.AreaSqm <= maxArea.Value);

            if (minFloor.HasValue)
                query = query.Where(l => l.Floor >= minFloor.Value);

            if (maxFloor.HasValue)
                query = query.Where(l => l.Floor <= maxFloor.Value);

            if (minLat.HasValue)
                query = query.Where(l => l.Lat >= minLat.Value);

            if (maxLat.HasValue)
                query = query.Where(l => l.Lat <= maxLat.Value);

            if (minLon.HasValue)
                query = query.Where(l => l.Lon >= minLon.Value);

            if (maxLon.HasValue)
                query = query.Where(l => l.Lon <= maxLon.Value);

            // Handle tags filter with AND semantics
            if (!string.IsNullOrEmpty(tags))
            {
                var tagList = tags.Split(',').Select(t => t.Trim()).ToList();
                foreach (var tag in tagList)
                {
                    query = query.Where(l => l.Tags.Contains($"\"{tag}\""));
                }
            }

            // Sort by ID and apply limit
            var listings = await query
                .OrderBy(l => l.Id)
                .Take(limit)
                .Select(l => new ListingSummary
                {
                    Id = l.Id,
                    Rooms = l.Rooms,
                    AreaSqm = l.AreaSqm,
                    Price = l.Price,
                    ListingType = l.ListingType,
                    Tags = l.Tags,
                    Lat = l.Lat,
                    Lon = l.Lon,
                    Floor = l.Floor
                })
                .ToListAsync();

            return Ok(listings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listings");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
    
    /// Get a single listing by ID
    [HttpGet("listings/{listingId}")]
    public async Task<IActionResult> GetListingById(string listingId)
    {
        try
        {
            var listing = await _context.Listings
                .FirstOrDefaultAsync(l => l.Id == listingId);

            if (listing == null)
                return NotFound(new { error = "Listing not found" });

            return Ok(listing);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listing by ID");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// Get clustered listings for map view
    [HttpGet("listings/clusters")]
    [Produces("application/json")]
    public async Task<IActionResult> GetListingsClusters(
        [FromQuery(Name = "min_lat")] double minLat,
        [FromQuery(Name = "max_lat")] double maxLat,
        [FromQuery(Name = "min_lon")] double minLon,
        [FromQuery(Name = "max_lon")] double maxLon,
        [FromQuery(Name = "min_rooms")] int? minRooms = null,
        [FromQuery(Name = "max_rooms")] int? maxRooms = null,
        [FromQuery(Name = "min_price")] double? minPrice = null,
        [FromQuery(Name = "max_price")] double? maxPrice = null,
        [FromQuery(Name = "listing_type")] string? listingType = null,
        [FromQuery(Name = "min_area")] double? minArea = null,
        [FromQuery(Name = "max_area")] double? maxArea = null,
        [FromQuery(Name = "min_floor")] int? minFloor = null,
        [FromQuery(Name = "max_floor")] int? maxFloor = null,
        [FromQuery] string? tags = null,
        [FromQuery(Name = "max_clusters")] int maxClusters = 25)
    {
        try
        {
            // Validate bbox
            if (minLat >= maxLat || minLon >= maxLon)
                return BadRequest(new { error = "Invalid bounding box: minLat must be < maxLat and minLon must be < maxLon" });

            // Validate maxClusters
            if (maxClusters < 1 || maxClusters > 10000)
                maxClusters = 25;

            // Build query with bbox and filters
            var query = _context.Listings.AsQueryable();

            // Apply bbox
            query = query.Where(l => l.Lat >= minLat && l.Lat <= maxLat && l.Lon >= minLon && l.Lon <= maxLon);

            // Apply optional filters
            if (minRooms.HasValue)
                query = query.Where(l => l.Rooms >= minRooms.Value);
            if (maxRooms.HasValue)
                query = query.Where(l => l.Rooms <= maxRooms.Value);
            if (minPrice.HasValue)
                query = query.Where(l => l.Price >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(l => l.Price <= maxPrice.Value);
            if (!string.IsNullOrEmpty(listingType))
                query = query.Where(l => l.ListingType == listingType.ToLower());
            if (minArea.HasValue)
                query = query.Where(l => l.AreaSqm >= minArea.Value);
            if (maxArea.HasValue)
                query = query.Where(l => l.AreaSqm <= maxArea.Value);
            if (minFloor.HasValue)
                query = query.Where(l => l.Floor >= minFloor.Value);
            if (maxFloor.HasValue)
                query = query.Where(l => l.Floor <= maxFloor.Value);
            if (!string.IsNullOrEmpty(tags))
            {
                var tagList = tags.Split(',').Select(t => t.Trim()).ToList();
                foreach (var tag in tagList)
                    query = query.Where(l => l.Tags.Contains($"\"{tag}\""));
            }

            // Get all matching listings
            var listings = await query
                .Select(l => new { l.Id, l.Lat, l.Lon })
                .ToListAsync();

            if (listings.Count == 0)
                return Ok(new List<object>());

            // Grid-based clustering
            var clusters = ClusterListings(listings.Cast<dynamic>().ToList(), maxClusters, minLat, maxLat, minLon, maxLon);

            return Ok(clusters);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting clusters");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    private List<object> ClusterListings(List<dynamic> listings, int maxClusters, double minLat, double maxLat, double minLon, double maxLon)
    {
        // Grid-based clustering: use floor so gridSize^2 <= maxClusters always
        int gridSize = Math.Max(1, (int)Math.Floor(Math.Sqrt(maxClusters)));
        double latStep = (maxLat - minLat) / gridSize;
        double lonStep = (maxLon - minLon) / gridSize;

        var grid = new Dictionary<(int, int), List<(double lat, double lon)>>();

        // Assign each listing to grid cell
        foreach (var listing in listings)
        {
            double lat = listing.Lat;
            double lon = listing.Lon;

            int latIndex = (int)((lat - minLat) / latStep);
            int lonIndex = (int)((lon - minLon) / lonStep);

            // Clamp to grid boundaries
            latIndex = Math.Max(0, Math.Min(gridSize - 1, latIndex));
            lonIndex = Math.Max(0, Math.Min(gridSize - 1, lonIndex));

            var key = (latIndex, lonIndex);
            if (!grid.ContainsKey(key))
                grid[key] = new List<(double, double)>();

            grid[key].Add((lat, lon));
        }

        // Convert grid to cluster response
        var clusters = new List<object>();
        foreach (var cell in grid)
        {
            if (cell.Value.Count == 0) continue;

            // Calculate centroid
            double avgLat = cell.Value.Average(p => p.lat);
            double avgLon = cell.Value.Average(p => p.lon);

            clusters.Add(new
            {
                lat = Math.Round(avgLat, 6),
                lon = Math.Round(avgLon, 6),
                count = cell.Value.Count
            });
        }

        // Sort by count descending - all clusters included (gridSize^2 <= maxClusters)
        return clusters.OrderByDescending(c => ((dynamic)c).count).ToList();
    }
}

