using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class ProfileImage
{
    [JsonProperty("small")]
    public string Small { get; set; }

    [JsonProperty("medium")]
    public string Medium { get; set; }

    [JsonProperty("large")]
    public string Large { get; set; }
}
