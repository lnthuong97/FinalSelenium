using Newtonsoft.Json;
using UnsplashTest.Models.Common;

namespace UnsplashTest.Models.Responses;

public class CollectionResponse
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("published_at")]
    public DateTime PublishedAt { get; set; }

    [JsonProperty("last_collected_at")]
    public DateTime LastCollectedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("featured")]
    public bool Featured { get; set; }

    [JsonProperty("total_photos")]
    public int TotalPhotos { get; set; }

    [JsonProperty("private")]
    public bool Private { get; set; }

    [JsonProperty("share_key")]
    public string ShareKey { get; set; }

    [JsonProperty("links")]
    public CollectionLinks Links { get; set; }

    [JsonProperty("user")]
    public User User { get; set; }

    [JsonProperty("cover_photo")]
    public CoverPhoto? CoverPhoto { get; set; }

    [JsonProperty("preview_photos")]
    public List<PreviewPhoto>? PreviewPhotos { get; set; }
}
