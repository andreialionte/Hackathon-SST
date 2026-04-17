using System.Text.Json.Serialization;

namespace HackatonStoneSoupTech_BE.Models;

public class Listing
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Rooms { get; set; }
    public double AreaSqm { get; set; }
    public double Price { get; set; }
    public string ListingType { get; set; } = string.Empty; // "sale" or "rent"
    public string Tags { get; set; } = string.Empty; // JSON array as string
    public double Lat { get; set; }
    public double Lon { get; set; }
    public int Floor { get; set; }
}

public class ListingSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("rooms")]
    public int Rooms { get; set; }
    [JsonPropertyName("area_sqm")]
    public double AreaSqm { get; set; }
    [JsonPropertyName("price")]
    public double Price { get; set; }
    [JsonPropertyName("listing_type")]
    public string ListingType { get; set; } = string.Empty;
    [JsonPropertyName("tags")]
    public string Tags { get; set; } = string.Empty;
    [JsonPropertyName("lat")]
    public double Lat { get; set; }
    [JsonPropertyName("lon")]
    public double Lon { get; set; }
    [JsonPropertyName("floor")]
    public int Floor { get; set; }
}
