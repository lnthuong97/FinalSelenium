using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class AlternativeSlugs
{
    [JsonProperty("en")] public string En { get; set; }
    [JsonProperty("es")] public string Es { get; set; }
    [JsonProperty("ja")] public string Ja { get; set; }
    [JsonProperty("fr")] public string Fr { get; set; }
    [JsonProperty("it")] public string It { get; set; }
    [JsonProperty("ko")] public string Ko { get; set; }
    [JsonProperty("de")] public string De { get; set; }
    [JsonProperty("pt")] public string Pt { get; set; }
    [JsonProperty("id")] public string Id { get; set; }
}
