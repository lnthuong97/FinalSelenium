using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class CollectionLinks
{
    [JsonProperty("self")]
    public string Self { get; set; }

    [JsonProperty("html")]
    public string Html { get; set; }

    [JsonProperty("photos")]
    public string Photos { get; set; }

    [JsonProperty("related")]
    public string Related { get; set; }
}
