using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the bank transfer payer.</summary>
public class CustomerBalanceTransactionResponseBankTransferPayer
{
    /// <summary>Payer bank account name.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Payer bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Payer bank name.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Associated Customer ID if the payer is a registered customer.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Payer email address.</summary>
    [JsonProperty("payer_email")]
    public string? PayerEmail { get; set; }

    /// <summary>Payer name.</summary>
    [JsonProperty("payer_name")]
    public string? PayerName { get; set; }
}
