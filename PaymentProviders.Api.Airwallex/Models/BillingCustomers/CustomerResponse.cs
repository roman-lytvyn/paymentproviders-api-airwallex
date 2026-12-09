using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CustomerResponse
{
    /// <summary>Address of the billing customer.</summary>
    [JsonProperty("address")]
    public CustomerAddress? Address { get; set; }

    /// <summary>Indicates whether automatic tax can be applied for this customer based on the customer's current address data and the seller’s tax registration for that jurisdiction.</summary>
    /// <seealso cref="CustomerResponseAutomaticTaxEligibility"/>
    [JsonProperty("automatic_tax_eligibility")]
    public string? AutomaticTaxEligibility { get; set; }

    /// <summary>Time when the billing customer was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Default currency to use when billing this customer in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("default_billing_currency")]
    public string? DefaultBillingCurrency { get; set; }

    /// <summary>ID of the default legal entity to use when billing this customer.</summary>
    [JsonProperty("default_legal_entity_id")]
    public string? DefaultLegalEntityId { get; set; }

    /// <summary>Additional description about the billing customer.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Email address of the billing customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>ID of the billing customer object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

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

    /// <summary>Tax identification number of the billing customer.</summary>
    [JsonProperty("tax_identification_number")]
    public string? TaxIdentificationNumber { get; set; }

    /// <summary>Type of the billing customer.</summary>
    /// <seealso cref="CustomerResponseType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Time when the billing customer was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
