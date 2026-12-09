using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase Order Contact Details.</summary>
public class PurchaseOrdersCreateRequestContactsShippingContact
{
    /// <summary>Name of the contact person.</summary>
    [JsonProperty("contact_name")]
    public string? ContactName { get; set; }

    /// <summary>Name of the company.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>Email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Phone number in E.164 format.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Address.</summary>
    [JsonProperty("address")]
    public PurchaseOrdersCreateRequestContactsShippingContactAddress? Address { get; set; }
}
