using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card program.</summary>
public class NonPciCardProgram
{
    /// <summary>Interchange percent of the card - This is only available for <c>sub_type="B2B_TRAVEL"</c> cards. Interchange can vary from 0.8 to 3.0, with increments of 0.1.</summary>
    [JsonProperty("interchange_percent")]
    public string? InterchangePercent { get; set; }

    /// <seealso cref="NonPciCardProgramPurpose"/>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }

    /// <summary>Sub type of the program - This is used for specific products under the defined program types. e.g <c>B2B_TRAVEL</c> which designates BINs for travel use cases (E.g OTAs).</summary>
    /// <seealso cref="NonPciCardProgramSubType"/>
    [JsonProperty("sub_type")]
    public string? SubType { get; set; }

    /// <summary>Card type - <c>PREPAID</c>, <c>DEBIT</c>, <c>CREDIT</c> or <c>DEFERRED_DEBIT</c>. <c>DEFERRED_DEBIT</c> is Deferred Debit card available for OTA (Online Travel Agent) customers only in UK/Europe countries. If card type is not set, the default card type which is a part of your account setting will be used.</summary>
    /// <seealso cref="NonPciCardProgramType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
