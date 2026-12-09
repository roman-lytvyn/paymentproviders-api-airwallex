using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Bank transfer instructions provided by Airwallex for the customer to transfer the funds to.</summary>
public class CustomerBalanceTransactionResponseBankTransferBankTransferInstructions
{
    /// <summary>Account holder name of the Airwallex bank account the customer transfers the funds to.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Account number of the Airwallex bank account the customer transfers the funds to.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank name of the Airwallex bank account the customer transfers the funds to.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }
}
