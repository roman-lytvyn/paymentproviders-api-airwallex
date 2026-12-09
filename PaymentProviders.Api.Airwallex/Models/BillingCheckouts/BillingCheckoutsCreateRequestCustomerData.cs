using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The prefilled information of the customer. Only applicable when <c>billing_customer_id</c> is not provided. Not applicable in <c>SETUP</c> mode.</summary>
public class BillingCheckoutsCreateRequestCustomerData
{
    /// <summary>The prefilled email of the customer. If this field or a <c>billing_customer_id</c> with an email on file is provided, the email will be prefilled and will not be editable during checkout. If neither is provided, Billing Checkout will prompt the customer to enter their email during the checkout process.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The prefilled name of the customer. If this field or a <c>billing_customer_id</c> with a name on file is provided, the name will be prefilled and will not be editable during checkout. If neither is provided, Billing Checkout will prompt the customer to enter their name during checkout.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Type of the billing customer, one of <c>BUSINESS</c> or <c>INDIVIDUAL</c>. If not provided, an "I am purchasing as a business" checkbox will be displayed during checkout for the customer to self-select.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
