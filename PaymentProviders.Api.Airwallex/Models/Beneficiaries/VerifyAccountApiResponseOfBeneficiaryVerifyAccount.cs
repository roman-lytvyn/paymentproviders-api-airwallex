using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class VerifyAccountApiResponseOfBeneficiaryVerifyAccount
{
    /// <summary>The high-level outcome of account verification. Could be one of the following: - <c>VERIFIED</c>: This is a valid account (name match is not guaranteed). - <c>INVALID</c>: This account does not exist. - <c>CANNOT_VERIFY</c>: We cannot verify this account due to external restrictions. - <c>EXTERNAL_SERVICE_UNAVAILABLE</c>: The request failed due to unavailability of external services. Trying again later.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Detailed verification results including name match results if available.</summary>
    [JsonProperty("details")]
    public BeneficiaryVerifyAccount? Details { get; set; }

    /// <summary>A descriptional message of the verification result.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
