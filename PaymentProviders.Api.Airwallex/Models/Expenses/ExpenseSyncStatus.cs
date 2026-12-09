namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Expense sync status.</summary>
public static class ExpenseSyncStatus
{
    public const string NotSynced = "NOT_SYNCED";

    public const string ReadyToSync = "READY_TO_SYNC";

    public const string Synced = "SYNCED";

    public const string SyncFailed = "SYNC_FAILED";
}
