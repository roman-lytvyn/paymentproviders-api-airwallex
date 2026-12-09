namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of report requested.</summary>
public static class PlatformReportsCreateRequestType
{
    /// <summary>All financial transactions having occurred on your Platform account and connected accounts.</summary>
    public const string TransactionReconReport = "TRANSACTION_RECON_REPORT";

    /// <summary>Details of all payouts out of your Platform account and connected accounts, across all payout statuses.</summary>
    public const string PayoutReport = "PAYOUT_REPORT";

    /// <summary>Balances of your Platform account and connected accounts.</summary>
    public const string BalanceReport = "BALANCE_REPORT";

    /// <summary>Account-related information for your Platform and connected accounts, including KYC &amp; KYB information.</summary>
    public const string AccountReport = "ACCOUNT_REPORT";

    /// <summary>All issuing transactions having occurred on your Platform account and connected accounts.</summary>
    public const string IssuingTransactionReport = "ISSUING_TRANSACTION_REPORT";

    /// <summary>A consolidated list of application fees that a Platform account charges its connected accounts.</summary>
    public const string ApplicationFeeReport = "APPLICATION_FEE_REPORT";

    /// <summary>Transactions across all Platform Liquidity Program accounts under your Platform account, including both program accounts and program subscriber accounts.</summary>
    public const string PlatformLiquidityTransactionReport = "PLATFORM_LIQUIDITY_TRANSACTION_REPORT";

    /// <summary>End-of-day balances across all Platform Liquidity Program accounts under your Platform account, with one record per program, currency, and UTC calendar day.</summary>
    public const string PlatformLiquidityEodBalanceReport = "PLATFORM_LIQUIDITY_EOD_BALANCE_REPORT";
}
