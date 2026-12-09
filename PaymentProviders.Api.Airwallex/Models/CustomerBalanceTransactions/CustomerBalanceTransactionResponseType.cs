namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The transaction type. One of: - <c>bank_transfer</c> - Adds bank transfer funds to the customer balance. - <c>bank_transfer_reversal</c> - Reverses a previous bank transfer transaction and deducts the corresponding amount from the customer balance. - <c>applied_to_payment</c> - Applies bank transfer funds from the customer balance to a payment, reducing the available customer balance. If the funds are applied to several payments, a separate Customer Balance Transaction is created for each payment.</summary>
public static class CustomerBalanceTransactionResponseType
{
    public const string BankTransfer = "bank_transfer";

    public const string BankTransferReversal = "bank_transfer_reversal";

    public const string AppliedToPayment = "applied_to_payment";
}
