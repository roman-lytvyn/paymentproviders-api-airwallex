using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The remitting bank account that Airwallex sends the reversal from.</summary>
public class CustomerBalanceTransactionResponseBankTransferReversalRemitter
{
    /// <summary>Name on the remitting bank account that Airwallex sends the reversal from.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Number of the remitting bank account that Airwallex sends the reversal from.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Reference that the merchant and payer can use to track bank transfer reversal progress with the payer's bank.</summary>
    [JsonProperty("bank_reference")]
    public string? BankReference { get; set; }
}
