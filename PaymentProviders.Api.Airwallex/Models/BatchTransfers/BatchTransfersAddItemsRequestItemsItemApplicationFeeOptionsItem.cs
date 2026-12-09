using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BatchTransfersAddItemsRequestItemsItemApplicationFeeOptionsItem
{
    /// <summary>A positive integer specifying the amount of the fee expressed in the smallest unit of the currency. e.g. cents for USD. This field is required only when type is FIXED.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Specify the currency of the application fee in ISO 4217 currency code format, e.g., USD, AUD. This field is required when the type is FIXED. When the type is PERCENTAGE and source_type is CONVERSION, the currency for the conversion if specified must be from the currency pair. If the currency is unspecified, the contra currency of the quote will be used.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The metadata of the application fee. The value should be set in key:value format. (e.g., id:1).</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Required if the type is PERCENTAGE, and the value to be provided depends on the transaction context. FX Conversions: The value acts as a markup on the FX rate, increasing the conversion cost by the specified percentage. Others: The value represents a direct fee calculated as a percentage of the transaction amount.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>Specify type of the source transaction.</summary>
    /// <seealso cref="SourceType"/>
    [JsonProperty("source_type")]
    public string? SourceType { get; set; }

    /// <summary>Define the type of fee calculation. If the <c>source_type</c> is <c>CONVERSION</c>, then the type must be <c>PERCENTAGE</c>.</summary>
    /// <seealso cref="BatchTransfersAddItemsRequestItemsItemApplicationFeeOptionsItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
