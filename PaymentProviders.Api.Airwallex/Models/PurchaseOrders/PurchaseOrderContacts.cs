using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase Order Contact Information.</summary>
public class PurchaseOrderContacts
{
    /// <summary>Purchase Order Contact Details.</summary>
    [JsonProperty("vendor_contact")]
    public PurchaseOrderContactDetails? VendorContact { get; set; }

    /// <summary>Purchase Order Contact Details.</summary>
    [JsonProperty("shipping_contact")]
    public PurchaseOrderContactDetails? ShippingContact { get; set; }

    /// <summary>Purchase Order Contact Details.</summary>
    [JsonProperty("billing_contact")]
    public PurchaseOrderContactDetails? BillingContact { get; set; }
}
