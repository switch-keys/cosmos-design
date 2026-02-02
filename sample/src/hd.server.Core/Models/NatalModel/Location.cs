using System.Text.Json;
using System.Text.Json.Serialization;

namespace hd.server.Core.Models.NatalModel;
public class Location
{
    private Location(GeocodeResponse response)
    {
        var result = response.Results.FirstOrDefault();

        PlaceId = result.PlaceId;
        Address = result.Address;
        Latitude = result.Geometry.Location.Latitude;
        Longitude = result.Geometry.Location.Longitude;
        Type = result.Geometry.LocationType;
    }
    public string PlaceId { get; private set; }
    public string Address { get; private set; }
    public float Latitude { get; private set; }

    public float Longitude { get; private set; }
    public string Type { get; private set; }
    public static Location New(string geocodeResponse) =>
            new(JsonSerializer.Deserialize<GeocodeResponse>(geocodeResponse));
    private class GeocodeResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodeResult> Results { get; set; }

        public class GeocodeResult
        {
            [JsonPropertyName("formatted_address")]
            public string Address { get; set; }

            [JsonPropertyName("geometry")]
            public GeocodeGeometry Geometry { get; set; }

            [JsonPropertyName("place_id")]
            public string PlaceId { get; set; }

            public class GeocodeGeometry 
            {
                [JsonPropertyName("location")]
                public GeocodeLocation Location { get; set; }

                [JsonPropertyName("location_type")]
                public string LocationType { get; set; }

                public class GeocodeLocation
                {
                    [JsonPropertyName("lat")]
                    public float Latitude { get; set; }

                    [JsonPropertyName("lng")]
                    public float Longitude { get; set; }
                }
            }

        }
    }
}
