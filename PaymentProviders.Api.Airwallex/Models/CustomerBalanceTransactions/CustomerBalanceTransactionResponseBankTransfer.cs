using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the bank transfer received. Present when <c>type</c> is <c>bank_transfer</c>.</summary>
public class CustomerBalanceTransactionResponseBankTransfer
{
    /// <summary>The bank transfer amount received from the customer. This may be more or less than the expected payment amount, for example in overpayment or underpayment scenarios.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Bank transfer instructions provided by Airwallex for the customer to transfer the funds to.</summary>
    [JsonProperty("bank_transfer_instructions")]
    public CustomerBalanceTransactionResponseBankTransferBankTransferInstructions? BankTransferInstructions { get; set; }

    /// <summary>Payment currency in 3-letter ISO 4217 currency code. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Details of the bank transfer payer.</summary>
    [JsonProperty("payer")]
    public CustomerBalanceTransactionResponseBankTransferPayer? Payer { get; set; }

    /// <summary>Time when the bank transfer funds were received.</summary>
    [JsonProperty("received_at")]
    public string? ReceivedAt { get; set; }

    /// <summary>Status of the bank transfer. One of: - <c>RECEIVED</c> - The funds have been received. - <c>PENDING_REVIEW</c> - The bank transfer requires review before it can be accepted. Airwallex will send you a Request for Information (RFI) — you must respond to the RFI for the fund to be applied to the payment. Review may take several days. - <c>FAILED</c> - The bank transfer was rejected during review or by the bank. - <c>SUCCEEDED</c> - The bank transfer has been accepted.</summary>
    /// <seealso cref="CustomerBalanceTransactionResponseBankTransferStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
