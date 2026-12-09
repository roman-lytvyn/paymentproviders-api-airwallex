using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the customer making a payment for this Payment Intent.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCustomer
{
    /// <summary>The name of the loyalty program.</summary>
    [JsonProperty("loyalty_program_name")]
    public string? LoyaltyProgramName { get; set; }

    /// <summary>Points or miles in the loyalty program.</summary>
    [JsonProperty("loyalty_program_points")]
    public long? LoyaltyProgramPoints { get; set; }

    /// <summary>Tier of the loyalty program. For example <c>Silver</c>, <c>Gold</c>, <c>Platinum</c>.</summary>
    [JsonProperty("loyalty_program_tier")]
    public string? LoyaltyProgramTier { get; set; }

    /// <summary>Customer account type. One of <c>GUEST</c>, <c>MEMBER</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
