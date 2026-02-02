using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace hd.server.Core.Models.NatalModel;
public class Timezone
{
    private Timezone(TimezoneResponse timezoneResponse)
    {
        Name = timezoneResponse.TimeZone;
        HasDayLightSavings = timezoneResponse.HasDayLightSaving;
        StandardOffsetSeconds = timezoneResponse.StandardOffset.Seconds;
        DstOffsetSeconds = timezoneResponse.DstInterval.DstOffset.Seconds;
    }
    public string Name { get; set; }
    public bool HasDayLightSavings { get; set; }
    public int StandardOffsetSeconds { get; set; }
    public int DstOffsetSeconds { get; set; }
    public float OffsetHours(bool dstActive) => (HasDayLightSavings && dstActive) ? 
        (float)DstOffsetSeconds / 3600 : (float)StandardOffsetSeconds / 3600;

    public static Timezone New(string response) => 
        new(JsonSerializer.Deserialize<TimezoneResponse>(response));
    public static DateTime ConvertedDateTime(string response) =>
        JsonSerializer.Deserialize<TimezoneConvertResponse>(response).Result.ConvertedDateTime;
    private class TimezoneResponse
    {
        [JsonPropertyName("timeZone")]
        public string TimeZone { get; set; }
        [JsonPropertyName("hasDayLightSaving")]
        public bool HasDayLightSaving { get; set; }
        [JsonPropertyName("standardUtcOffset")]
        public TimezoneOffset StandardOffset { get; set; }
        [JsonPropertyName("dstInterval")]
        public TimezoneDstInterval DstInterval { get; set; }

        public class TimezoneOffset
        {
            [JsonPropertyName("seconds")]
            public int Seconds { get; set; }
        }
        public class TimezoneDstInterval
        {
            [JsonPropertyName("dstOffsetToUtc")]
            public TimezoneOffset DstOffset { get; set; }
        }
    }
    private class TimezoneConvertResponse
    {
        [JsonPropertyName("conversionResult")]
        public TimezoneConvertResult Result { get; set; }
        public class TimezoneConvertResult
        {
            [JsonPropertyName("dateTime")]
            public DateTime ConvertedDateTime { get; set; }
            [JsonPropertyName("dstActive")]
            public bool DstActive { get; set; }
        }
    }
}
