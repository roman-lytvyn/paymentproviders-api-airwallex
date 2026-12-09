using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CheckoutLineItem
{
    /// <summary>List of discounts to be applied to the line items. Discounts of line items are applied before subscription or invoice discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<DiscountInstruction>? Discounts { get; set; }

    /// <summary>ID of the Price object. Mutually exclusive with <c>rate_card_id</c>.</summary>
    [JsonProperty("price_id")]
    public string? PriceId { get; set; }

    /// <summary>The quantity of the line item being purchased.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>ID of the Rate Card object. Mutually exclusive with <c>price_id</c>.</summary>
    [JsonProperty("rate_card_id")]
    public string? RateCardId { get; set; }

    /// <summary>Pinned Rate Card version number. Present when <c>rate_card_id</c> is set.</summary>
    [JsonProperty("rate_card_version")]
    public long? RateCardVersion { get; set; }

    /// <summary>The effective tax percent of this line item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }
}
