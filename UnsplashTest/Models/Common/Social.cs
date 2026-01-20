using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class Social
{
    [JsonProperty("instagram_username")]
    public string? InstagramUsername { get; set; }

    [JsonProperty("portfolio_url")]
    public string? PortfolioUrl { get; set; }

    [JsonProperty("twitter_username")]
    public string? TwitterUsername { get; set; }

    [JsonProperty("paypal_email")]
    public string? PaypalEmail { get; set; }
}
