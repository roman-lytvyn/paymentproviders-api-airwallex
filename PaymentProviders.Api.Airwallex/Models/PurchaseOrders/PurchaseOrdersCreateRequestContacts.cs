using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase Order Contact Information.</summary>
public class PurchaseOrdersCreateRequestContacts
{
    /// <summary>Purchase Order Contact Details.</summary>
    [JsonProperty("vendor_contact")]
    public PurchaseOrdersCreateRequestContactsVendorContact? VendorContact { get; set; }

    /// <summary>Purchase Order Contact Details.</summary>
    [JsonProperty("shipping_contact")]
    public PurchaseOrdersCreateRequestContactsShippingContact? ShippingContact { get; set; }

    /// <summary>Purchase Order Contact Details.</summary>
    [JsonProperty("billing_contact")]
    public PurchaseOrdersCreateRequestContactsBillingContact? BillingContact { get; set; }
}
