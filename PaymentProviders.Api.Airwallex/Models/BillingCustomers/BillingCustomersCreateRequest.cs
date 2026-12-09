using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BillingCustomersCreateRequest
{
    /// <summary>Address of the billing customer.</summary>
    [JsonProperty("address")]
    public BillingCustomersCreateRequestAddress? Address { get; set; }

    /// <summary>Default currency to use when billing this customer in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("default_billing_currency")]
    public string? DefaultBillingCurrency { get; set; }

    /// <summary>ID of the default legal entity to use when billing this customer. You can get this ID from the <c>legal_entity_id</c> in the response of the Retrieve account details API.</summary>
    [JsonProperty("default_legal_entity_id")]
    public string? DefaultLegalEntityId { get; set; }

    /// <summary>Additional description about the billing customer.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Email address of the billing customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name of the billing customer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Internal nickname for the billing customer.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Phone number of the billing customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Tax identification number of the billing customer.</summary>
    [JsonProperty("tax_identification_number")]
    public string? TaxIdentificationNumber { get; set; }

    /// <summary>Type of the billing customer. Defaults to <c>BUSINESS</c> if <c>tax_identification_number</c> exists. Otherwise defaults to <c>INDIVIDUAL</c>.</summary>
    /// <seealso cref="BillingCustomersCreateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
