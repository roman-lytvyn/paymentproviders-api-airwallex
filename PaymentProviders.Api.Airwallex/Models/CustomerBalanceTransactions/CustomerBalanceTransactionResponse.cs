using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A transaction that records a change in the balance of funds held on behalf of a customer. For more about customer balances and how they apply to bank transfers, see the Customer balance transactions guide.</summary>
public class CustomerBalanceTransactionResponse
{
    /// <summary>Details of the funds applied to a payment. Present when <c>type</c> is <c>applied_to_payment</c>. If the funds are applied to several payments, a separate Customer Balance Transaction is created for each payment.</summary>
    [JsonProperty("applied_to_payment")]
    public CustomerBalanceTransactionResponseAppliedToPayment? AppliedToPayment { get; set; }

    /// <summary>Details of the bank transfer received. Present when <c>type</c> is <c>bank_transfer</c>.</summary>
    [JsonProperty("bank_transfer")]
    public CustomerBalanceTransactionResponseBankTransfer? BankTransfer { get; set; }

    /// <summary>Details of the bank transfer reversal. Present when <c>type</c> is <c>bank_transfer_reversal</c>.</summary>
    [JsonProperty("bank_transfer_reversal")]
    public CustomerBalanceTransactionResponseBankTransferReversal? BankTransferReversal { get; set; }

    /// <summary>Time at which the Customer Balance Transaction was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique ID for the Customer Balance Transaction.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The transaction type. One of: - <c>bank_transfer</c> - Adds bank transfer funds to the customer balance. - <c>bank_transfer_reversal</c> - Reverses a previous bank transfer transaction and deducts the corresponding amount from the customer balance. - <c>applied_to_payment</c> - Applies bank transfer funds from the customer balance to a payment, reducing the available customer balance. If the funds are applied to several payments, a separate Customer Balance Transaction is created for each payment.</summary>
    /// <seealso cref="CustomerBalanceTransactionResponseType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Time at which the Customer Balance Transaction was last updated or operated on.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
