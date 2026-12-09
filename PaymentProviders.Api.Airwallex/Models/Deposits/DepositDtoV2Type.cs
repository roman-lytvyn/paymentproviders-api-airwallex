namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of this deposit.</summary>
public static class DepositDtoV2Type
{
    public const string BankTransfer = "BANK_TRANSFER";

    public const string DirectDebit = "DIRECT_DEBIT";

    public const string DigitalWalletTransfer = "DIGITAL_WALLET_TRANSFER";

    public const string AggregateFunds = "AGGREGATE_FUNDS";

    public const string StablecoinTransfer = "STABLECOIN_TRANSFER";
}
