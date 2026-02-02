using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Web;
using hd.server.Core.Models.NatalModel;
using hd.server.Core.Services.Interfaces;
using System.Diagnostics;

namespace hd.server.Core.Services;
public class SpaceTimeService(HttpClient _httpClient) : ISpaceTimeService
{
    private static readonly string _mapsKey = "AIzaSyDm6gyGsA6lx1WKPQzmql4TbEB44gXvggw";
    private static readonly string _mapsUrl = "https://maps.googleapis.com/maps/api";
    private static readonly string _timeUrl = "https://timeapi.io/api";

    public async Task<SpaceTime> Get(string place, DateTime localDate)
        => await Get(await GetLocation(place), localDate);
    
    public async Task<SpaceTime> Get(Location location, DateTime localDateTime) 
        => SpaceTime.New(localDateTime, await ToUtc(localDateTime, location), location);

    public async Task<SpaceTime> GetDesign(SpaceTime birthSpaceTime)
    {
        var location = birthSpaceTime.Location;
        var birthDateTime = birthSpaceTime.Date;
        var birthDegree = birthSpaceTime.PlanetPositions.SingleOrDefault(p => p.PlanetId == PlanetId.Sun).Longitude;
        var targetDegree = birthDegree - 88;

        var designDateTime = birthDateTime.AddDays(-88);
        var designSpaceTime = await Get(location, designDateTime);
        var actualDegree = designSpaceTime.PlanetPositions.SingleOrDefault(p => p.PlanetId == PlanetId.Sun).Longitude;
        if (targetDegree < 0 && actualDegree > 0)
            actualDegree -= 360;

        var days = 0.0F - (88.0F) / (birthDegree - actualDegree) * (88.0F);
        designDateTime = birthDateTime.AddDays(days);
        designSpaceTime = await Get(location, designDateTime);

        return designSpaceTime;
    }
    public async Task<SpaceTime> GetCurrent(string currentPlace)
    {
        var location = await GetLocation(currentPlace);
        var utcDate = DateTime.UtcNow;

        return SpaceTime.New(utcDate, utcDate, location);
    }
    private async Task<Location> GetLocation(string place)
    {
        var uri = $"{_mapsUrl}/geocode/json?key={_mapsKey}&address={place}";
        var response = await _httpClient.GetAsync(uri);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        
        return Location.New(body);
    }
    private async Task<DateTime> ToUtc(DateTime localDateTime, Location location)
    {
        var timezone = await GetTimezone(location);

        var uri = $"{_timeUrl}/Conversion/ConvertTimeZone";
        var body = JsonSerializer.Serialize(new
        {
            fromTimeZone = timezone.Name,
            dateTime = localDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
            toTimeZone = "UTC",
            dstAmbiguity = ""
        });
        var content = new StringContent(body, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(uri, content);
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();

        return Timezone.ConvertedDateTime(responseBody);
    }
    private async Task<Timezone> GetTimezone(Location location)
    {
        var uri = $"{_timeUrl}/TimeZone/coordinate?latitude={location.Latitude}&longitude={location.Longitude}";

        var response = await _httpClient.GetAsync(uri);
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();

        return Timezone.New(responseBody);
    }
}
