using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Provides configuration for the Billing Checkout to collect information from customers.</summary>
public class BillingCheckoutsCreateRequestCustomerDataCollection
{
    /// <summary>Controls whether the billing address will be collected during checkout. - <c>AUTO</c>: Billing address will only be collected when necessary. Specifically, when automatic tax is enabled, or tax_id is collected. - <c>REQUIRED</c>: Billing address will always be collected. Defaults to <c>AUTO</c>.</summary>
    [JsonProperty("billing_address")]
    public string? BillingAddress { get; set; }

    /// <summary>Controls whether the tax ID will be collected for business customer during checkout. One of <c>OPTIONAL_IF_SUPPORTED</c>, <c>DISABLED</c>, <c>REQUIRED_IF_SUPPORTED</c>. - <c>DISABLED</c>: Tax id will not be collected. - <c>OPTIONAL_IF_SUPPORTED</c>: Tax id will be optionally collected in the supported countries, by displaying a checkbox "I am purchasing as business". - <c>REQUIRED_IF_SUPPORTED</c>: Tax id will always be collected if the country is in the supported list. Defaults to <c>DISABLED</c> when <c>customer_data.type</c> is <c>INDIVIDUAL</c>. Otherwise, defaults to <c>OPTIONAL_IF_SUPPORTED</c>, including for existing customers referenced by <c>billing_customer_id</c>.</summary>
    [JsonProperty("tax_id")]
    public string? TaxId { get; set; }
}
