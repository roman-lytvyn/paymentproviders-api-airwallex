using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card program.</summary>
public class CardsCreateRequestProgram
{
    /// <summary>Optional 6- or 8-digit network BIN. If provided, the requested BIN is used only if it is active, mapped to your program, and compatible with the card. Otherwise, the request is rejected with an <c>ineligible_bin</c> error. If omitted, Airwallex selects an eligible BIN automatically. Values that are not 6 or 8 digits return <c>invalid_bin_format</c>. This field is available only to accounts enabled for BIN selection. Contact your Airwallex Account Manager to request access.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Interchange percent of the card - This is only available for <c>sub_type="B2B_TRAVEL"</c> cards. Interchange can vary from 0.8 to 3.0, with increments of 0.1.</summary>
    [JsonProperty("interchange_percent")]
    public string? InterchangePercent { get; set; }

    /// <summary><c>COMMERCIAL</c>: A card used for business purposes backed by funding belonging to a business. <c>CONSUMER</c>: A card used for personal purposes backed by funding belonging to an individual.</summary>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }

    /// <summary>Sub type of the program - This is used for specific products under the defined program types. e.g <c>B2B_TRAVEL</c> which designates BINs for travel use cases (E.g OTAs).</summary>
    [JsonProperty("sub_type")]
    public string? SubType { get; set; }

    /// <summary>Card type - <c>PREPAID</c>, <c>DEBIT</c>, <c>CREDIT</c> or <c>DEFERRED_DEBIT</c>. <c>DEFERRED_DEBIT</c> is Deferred Debit card available for OTA (Online Travel Agent) customers only in UK/Europe countries. If card type is not set, the default card type which is a part of your account setting will be used.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
