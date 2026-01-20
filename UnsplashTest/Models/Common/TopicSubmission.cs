using Newtonsoft.Json;

namespace UnsplashTest.Models.Common;

public class TopicSubmission
{
    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("approved_on")]
    public DateTime ApprovedOn { get; set; }
}