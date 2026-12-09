using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Bank Transfer information. This must be provided if <c>type</c> is set to <c>bank_transfer</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodBankTransfer
{
    /// <summary>The name of the bank. Supported banks are: ID: <c>mandiri</c>, <c>danamon</c>, <c>cimb_niaga</c>, <c>permata</c>, <c>maybank</c>, <c>bri</c>, <c>bni</c>. You can call API to retrieve the available bank names.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Expiry time of this attempt, in ISO-8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The type of GA mode. One of <c>PAYMENT_GA</c>, <c>PAYER_GA</c>.</summary>
    [JsonProperty("ga_mode")]
    public string? GaMode { get; set; }

    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>The type of Transfer. One of <c>SWIFT</c>, <c>LOCAL</c>, <c>BOTH</c>.</summary>
    [JsonProperty("transfer_type")]
    public string? TransferType { get; set; }
}
