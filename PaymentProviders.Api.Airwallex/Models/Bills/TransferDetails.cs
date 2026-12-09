using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the transfer used to pay the bill.</summary>
public class TransferDetails
{
    /// <summary>Unique identifier of the transfer.</summary>
    [JsonProperty("transfer_id")]
    public string? TransferId { get; set; }

    /// <summary>Unique identifier of the Airwallex account associated with the wallet that funded the transfer.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Whether this transfer payment pays multiple bills.</summary>
    [JsonProperty("multi_bill")]
    public bool? MultiBill { get; set; }

    /// <summary>Transfer amount in the source currency before conversion.</summary>
    [JsonProperty("source_amount")]
    public string? SourceAmount { get; set; }

    /// <summary>Currency of the original transfer, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("source_currency")]
    public string? SourceCurrency { get; set; }

    /// <summary>Date when the transfer was made, in ISO8601 format.</summary>
    [JsonProperty("transfer_date")]
    public string? TransferDate { get; set; }
}
