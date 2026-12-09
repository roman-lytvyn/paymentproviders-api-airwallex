using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class EmbeddedFinanceOffboarding
{
    /// <summary>Optional comment specified in the request.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>The time when this case was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>A unique ID of the offboarding case.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Reason for the offboarding specified in the request.</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>Status of the offboarding case. One of: <c>PENDING</c>, <c>COMPLETED</c>, <c>CANCELLED</c>. While an offboarding is <c>PENDING</c>, the connected account status does not change. After the offboarding is <c>COMPLETED</c>, the account enters pending closure and the client API returns <c>SUSPENDED</c> on all API versions. After a 30-day grace period the account is permanently closed (<c>CLOSED</c> from API version <c>2026-08-21</c>; <c>SUSPENDED</c> on earlier versions).</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time when this case was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
