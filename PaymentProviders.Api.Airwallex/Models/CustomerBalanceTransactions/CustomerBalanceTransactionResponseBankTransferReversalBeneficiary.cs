using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The beneficiary of the bank transfer reversal, that is, the payer who receives the reversed funds.</summary>
public class CustomerBalanceTransactionResponseBankTransferReversalBeneficiary
{
    /// <summary>Beneficiary bank account holder name.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Beneficiary bank account number. Either the account number or the IBAN is provided.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank name of the beneficiary's bank account.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }
}
