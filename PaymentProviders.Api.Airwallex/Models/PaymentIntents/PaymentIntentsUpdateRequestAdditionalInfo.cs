using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional info for the transaction.</summary>
public class PaymentIntentsUpdateRequestAdditionalInfo
{
    /// <summary>Additional info for account funding transactions to ensure compliance with card networks.</summary>
    [JsonProperty("account_funding_data")]
    public PaymentIntentsUpdateRequestAdditionalInfoAccountFundingData? AccountFundingData { get; set; }

    /// <summary>(Optional) Additional customer information to be sent to the external risk control system. This information may increase the success rate of your transactions if provided.</summary>
    [JsonProperty("customer_activity_data")]
    public PaymentIntentsUpdateRequestAdditionalInfoCustomerActivityData? CustomerActivityData { get; set; }

    /// <summary>Level 2 &amp; Level 3 data that will be sent to card schemes. By providing Level 2 or Level 3 data with your transactions, you may be able to qualify for reduced interchange rates.</summary>
    [JsonProperty("enhanced_scheme_data")]
    public PaymentIntentsUpdateRequestAdditionalInfoEnhancedSchemeData? EnhancedSchemeData { get; set; }
}
