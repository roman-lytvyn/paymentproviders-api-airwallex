using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Your store's anticipated volume of transactions in the next 12 months with Airwallex.</summary>
public class AccountsCreateRequestAccountDetailsStoreDetailsEstimatedTransactionVolume
{
    /// <summary>The average transaction size of your store.</summary>
    [JsonProperty("average_amount_per_transaction")]
    public string? AverageAmountPerTransaction { get; set; }

    /// <summary>Currency of the transaction volume. (3-letter ISO 4217 currency code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The maximum transaction size of your store.</summary>
    [JsonProperty("max_amount_per_transaction")]
    public string? MaxAmountPerTransaction { get; set; }

    /// <summary>The average monthly volume of your store.</summary>
    [JsonProperty("monthly_transaction_amount")]
    public string? MonthlyTransactionAmount { get; set; }
}
