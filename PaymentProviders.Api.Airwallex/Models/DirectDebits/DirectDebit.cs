using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Paged results.</summary>
public class DirectDebit
{
    /// <summary>The amount of this direct debit.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The timestamp this direct debit was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency (3-letter ISO-4217 code) of this direct debit.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A unique id of this direct debit.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The global account id of this direct debit.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>The status of direct debit transaction.</summary>
    /// <seealso cref="DirectDebitStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The debtor's name of this direct debit.</summary>
    [JsonProperty("debtor_name")]
    public string? DebtorName { get; set; }

    /// <summary>The statement reference of this direct debit.</summary>
    [JsonProperty("statement_ref")]
    public string? StatementRef { get; set; }

    /// <summary>The unique identifier of the related mandate.</summary>
    [JsonProperty("mandate_id")]
    public string? MandateId { get; set; }
}
