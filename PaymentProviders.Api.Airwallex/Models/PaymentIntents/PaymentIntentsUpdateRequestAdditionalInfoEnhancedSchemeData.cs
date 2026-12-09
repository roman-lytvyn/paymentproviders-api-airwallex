using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Level 2 &amp; Level 3 data that will be sent to card schemes. By providing Level 2 or Level 3 data with your transactions, you may be able to qualify for reduced interchange rates.</summary>
public class PaymentIntentsUpdateRequestAdditionalInfoEnhancedSchemeData
{
    /// <summary>Details of the customer making a payment for this Payment Intent.</summary>
    [JsonProperty("customer")]
    public PaymentIntentsUpdateRequestAdditionalInfoEnhancedSchemeDataCustomer? Customer { get; set; }

    /// <summary>Tax identifier of the customer. Maximum of 13 characters.</summary>
    [JsonProperty("customer_tax_identifier")]
    public string? CustomerTaxIdentifier { get; set; }

    /// <summary>The total charges for any import or export duty included in the transaction. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("duty_amount")]
    public decimal? DutyAmount { get; set; }

    /// <summary>Invoice reference number. Maximum of 17 characters.</summary>
    [JsonProperty("invoice_reference")]
    public string? InvoiceReference { get; set; }

    /// <summary>The amount of state or provincial tax on the transaction amount. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("local_tax_amount")]
    public decimal? LocalTaxAmount { get; set; }

    /// <summary>Tax identifier of the merchant. This can be a VAT / GST / other tax related identifier. Maximum of 20 characters.</summary>
    [JsonProperty("merchant_tax_identifier")]
    public string? MerchantTaxIdentifier { get; set; }

    /// <summary>The amount of national tax on the transaction amount. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("national_tax_amount")]
    public decimal? NationalTaxAmount { get; set; }

    /// <summary>Product list.</summary>
    [JsonProperty("products")]
    public List<PaymentIntentsUpdateRequestAdditionalInfoEnhancedSchemeDataProductsItem>? Products { get; set; }

    /// <summary>Shipping information.</summary>
    [JsonProperty("shipping")]
    public PaymentIntentsUpdateRequestAdditionalInfoEnhancedSchemeDataShipping? Shipping { get; set; }

    /// <summary>The first 2,4 or 6 digits of UNSPSC Commodity Code that best categorizes the items being purchased. If the items belong to different categories, choose a category that best represents the items. Maximum of 15 characters.</summary>
    [JsonProperty("summary_commodity_code")]
    public string? SummaryCommodityCode { get; set; }

    /// <summary>The total amount of sales tax or value added tax (VAT) on the transaction amount. This amount must be expressed in the original currency of the transaction.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }

    /// <summary>Value added tax invoice reference number. Maximum of 15 characters.</summary>
    [JsonProperty("vat_invoice_reference")]
    public string? VatInvoiceReference { get; set; }
}
