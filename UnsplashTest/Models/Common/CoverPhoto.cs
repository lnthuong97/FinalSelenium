using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class CoverPhoto
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("slug")]
    public string Slug { get; set; }

    [JsonProperty("alternative_slugs")]
    public AlternativeSlugs AlternativeSlugs { get; set; }

    [JsonProperty("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("promoted_at")]
    public DateTime? PromotedAt { get; set; }

    [JsonProperty("width")]
    public int Width { get; set; }

    [JsonProperty("height")]
    public int Height { get; set; }

    [JsonProperty("color")]
    public string Color { get; set; }

    [JsonProperty("blur_hash")]
    public string BlurHash { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("alt_description")]
    public string? AltDescription { get; set; }

    [JsonProperty("breadcrumbs")]
    public List<object> Breadcrumbs { get; set; }

    [JsonProperty("urls")]
    public Urls Urls { get; set; }

    [JsonProperty("links")]
    public PhotoLinks Links { get; set; }

    [JsonProperty("likes")]
    public int Likes { get; set; }

    [JsonProperty("liked_by_user")]
    public bool LikedByUser { get; set; }

    [JsonProperty("bookmarked")]
    public bool Bookmarked { get; set; }

    [JsonProperty("current_user_collections")]
    public List<object> CurrentUserCollections { get; set; }

    [JsonProperty("sponsorship")]
    public object? Sponsorship { get; set; }

    [JsonProperty("topic_submissions")]
    public Dictionary<string, TopicSubmission> TopicSubmissions { get; set; }

    [JsonProperty("asset_type")]
    public string AssetType { get; set; }

    [JsonProperty("user")]
    public User User { get; set; }
}
