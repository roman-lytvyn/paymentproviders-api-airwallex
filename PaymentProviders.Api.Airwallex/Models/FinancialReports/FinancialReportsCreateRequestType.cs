namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of financial report to create.</summary>
public static class FinancialReportsCreateRequestType
{
    public const string AccountStatementReport = "ACCOUNT_STATEMENT_REPORT";

    public const string BalanceActivityReport = "BALANCE_ACTIVITY_REPORT";

    public const string OnlinePaymentsTransactionReport = "ONLINE_PAYMENTS_TRANSACTION_REPORT";

    public const string SettlementReport = "SETTLEMENT_REPORT";

    public const string TransactionReconReport = "TRANSACTION_RECON_REPORT";
}
