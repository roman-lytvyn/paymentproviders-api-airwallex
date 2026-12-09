using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Vendor Update Sync Status Payload.</summary>
public class VendorsSyncRequest
{
    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Error message for sync failures. Only applicable when sync_status is <c>SYNC_FAILED</c>.</summary>
    [JsonProperty("sync_error_message")]
    public string? SyncErrorMessage { get; set; }
}
