using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class UserLinks
{
    [JsonProperty("self")]
    public string Self { get; set; }

    [JsonProperty("html")]
    public string Html { get; set; }

    [JsonProperty("photos")]
    public string Photos { get; set; }

    [JsonProperty("likes")]
    public string Likes { get; set; }

    [JsonProperty("portfolio")]
    public string Portfolio { get; set; }
}
