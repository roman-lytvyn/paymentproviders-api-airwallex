using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional info for the transaction.</summary>
public class PaymentIntentsCreateRequestAdditionalInfo
{
    /// <summary>Additional info for account funding transactions to ensure compliance with card networks.</summary>
    [JsonProperty("account_funding_data")]
    public PaymentIntentsCreateRequestAdditionalInfoAccountFundingData? AccountFundingData { get; set; }

    /// <summary>(Optional) Additional customer information to be sent to the external risk control system. This information may increase the success rate of your transactions if provided.</summary>
    [JsonProperty("customer_activity_data")]
    public PaymentIntentsCreateRequestAdditionalInfoCustomerActivityData? CustomerActivityData { get; set; }

    /// <summary>Level 2 &amp; Level 3 data that will be sent to card schemes. By providing Level 2 or Level 3 data with your transactions, you may be able to qualify for reduced interchange rates.</summary>
    [JsonProperty("enhanced_scheme_data")]
    public PaymentIntentsCreateRequestAdditionalInfoEnhancedSchemeData? EnhancedSchemeData { get; set; }

    /// <summary>The additional information for online ticket agency data.</summary>
    [JsonProperty("online_ticket_agency_data")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTicketAgencyData? OnlineTicketAgencyData { get; set; }

    /// <summary>The additional information for online travel agency data.</summary>
    [JsonProperty("online_travel_agency_data")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyData? OnlineTravelAgencyData { get; set; }
}
