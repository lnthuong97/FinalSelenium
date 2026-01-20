using Newtonsoft.Json;

namespace UnsplashTest.Models.Requests;

public class UserProfileRequest
{
    [JsonProperty("username")]
    public string? Username { get; set; }
   
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    [JsonProperty("last_name")]
    public string? LastName { get; set; }
    [JsonProperty("email")]
    public string? Email { get; set; }
    [JsonProperty("url")]
    public string? Url { get; set; }
    [JsonProperty("location")]
    public string? Location { get; set; }
    [JsonProperty("bio")]
    public string? Bio {  get; set; }
    [JsonProperty("instagram_username")]
    public string? InstagramUsername { get; set; }
}
