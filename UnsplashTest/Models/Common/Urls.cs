using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class Urls
{
    [JsonProperty("raw")] public string Raw { get; set; }
    [JsonProperty("full")] public string Full { get; set; }
    [JsonProperty("regular")] public string Regular { get; set; }
    [JsonProperty("small")] public string Small { get; set; }
    [JsonProperty("thumb")] public string Thumb { get; set; }
    [JsonProperty("small_s3")] public string SmallS3 { get; set; }
}