using System.Text.Json.Serialization;

namespace StackOverMetrics.Shared.StackOverflow;

public class OwnerResponse
{
    [JsonPropertyName("account_id")]
    public long AccountId { get; set; }

    [JsonPropertyName("reputation")]
    public int Reputation { get; set; }

    [JsonPropertyName("user_id")]
    public long UserId { get; set; }

    [JsonPropertyName("user_type")]
    public string UserType { get; set; }

    [JsonPropertyName("accept_rate")]
    public int? AcceptRate { get; set; }

    [JsonPropertyName("profile_image")]
    public string ProfileImage { get; set; }

    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; }

    [JsonPropertyName("link")]
    public string Link { get; set; }
}