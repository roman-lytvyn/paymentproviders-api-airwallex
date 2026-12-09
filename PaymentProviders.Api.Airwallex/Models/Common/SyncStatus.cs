namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Sync status for an accounting system.</summary>
public static class SyncStatus
{
    public const string NotSynced = "NOT_SYNCED";

    public const string Synced = "SYNCED";

    public const string SyncFailed = "SYNC_FAILED";
}
