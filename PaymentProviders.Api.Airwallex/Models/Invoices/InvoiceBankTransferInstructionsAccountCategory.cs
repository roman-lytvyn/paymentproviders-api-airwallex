namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Category of the receiving bank account. One of <c>CHECKING</c>, <c>SAVINGS</c>, or <c>BUSINESS</c>.</summary>
public static class InvoiceBankTransferInstructionsAccountCategory
{
    public const string Checking = "CHECKING";

    public const string Savings = "SAVINGS";

    public const string Business = "BUSINESS";
}
