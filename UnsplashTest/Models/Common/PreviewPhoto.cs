using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class PreviewPhoto
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("slug")]
    public string Slug { get; set; }

    [JsonProperty("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("blur_hash")]
    public string BlurHash { get; set; }

    [JsonProperty("asset_type")]
    public string AssetType { get; set; }

    [JsonProperty("urls")]
    public Urls Urls { get; set; }
}