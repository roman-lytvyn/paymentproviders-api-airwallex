using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>(Optional) Additional customer information to be sent to the external risk control system. This information may increase the success rate of your transactions if provided.</summary>
public class PaymentIntentsUpdateRequestAdditionalInfoCustomerActivityData
{
    /// <summary>Customer account type. One of <c>GUEST</c>, <c>PRIVATE</c>, <c>BUSINESS</c>, <c>VIP</c>, <c>MERCHANT_OPERATED</c>, <c>TRIAL</c>, <c>MERCHANT_EMPLOYEE</c>, <c>PREMIUM_PAID</c>, <c>SMALL_BUSINESS</c>, <c>AGENT</c>.</summary>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>Date at which the customer completes the first order on the merchant's site.</summary>
    [JsonProperty("first_successful_order_date")]
    public string? FirstSuccessfulOrderDate { get; set; }

    /// <summary>The public IP address used by the customer in the last login.</summary>
    [JsonProperty("last_login_ip_address")]
    public string? LastLoginIpAddress { get; set; }

    /// <summary>The last time at which the customer modified their account in the merchant's system. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("last_modified_at")]
    public string? LastModifiedAt { get; set; }

    /// <summary>Social network data related to the customer.</summary>
    [JsonProperty("linked_social_networks")]
    public List<PaymentIntentsUpdateRequestAdditionalInfoCustomerActivityDataLinkedSocialNetworksItem>? LinkedSocialNetworks { get; set; }

    /// <summary>The purchase summaries of this customer with different payment methods in the merchant's system for risk analysis.</summary>
    [JsonProperty("purchase_summaries")]
    public List<PaymentIntentsUpdateRequestAdditionalInfoCustomerActivityDataPurchaseSummariesItem>? PurchaseSummaries { get; set; }

    /// <summary>Whether the customer registers through social media. Default to <c>false</c>.</summary>
    [JsonProperty("registered_via_social_media")]
    public bool? RegisteredViaSocialMedia { get; set; }

    /// <summary>Date at which the customer registers on the merchant's site.</summary>
    [JsonProperty("registration_date")]
    public string? RegistrationDate { get; set; }

    /// <summary>The public IP address used by the customer when registering on the merchant's site.</summary>
    [JsonProperty("registration_ip_address")]
    public string? RegistrationIpAddress { get; set; }
}
