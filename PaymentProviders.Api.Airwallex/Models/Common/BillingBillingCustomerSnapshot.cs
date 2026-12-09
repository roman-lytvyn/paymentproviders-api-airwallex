using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Snapshot of the billing customer.</summary>
public class BillingBillingCustomerSnapshot
{
    /// <summary>Address of the billing customer.</summary>
    [JsonProperty("address")]
    public CustomerAddress? Address { get; set; }

    /// <summary>Email address of the billing customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Name of the billing customer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Phone number of the billing customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Tax identification number of the billing customer.</summary>
    [JsonProperty("tax_identification_number")]
    public string? TaxIdentificationNumber { get; set; }

    /// <summary>Type of the billing customer.</summary>
    /// <seealso cref="BillingBillingCustomerSnapshotType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
