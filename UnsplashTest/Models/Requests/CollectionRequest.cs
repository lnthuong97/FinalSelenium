using Newtonsoft.Json;

namespace UnsplashTest.Models.Requests;
public class CollectionRequest
{
    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; } = String.Empty;

    [JsonProperty("private")]
    public bool Private { get; set; } = false; 
}
