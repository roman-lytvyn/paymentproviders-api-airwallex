using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Expense Update Payload.</summary>
public class ExpensesSyncRequest
{
    /// <summary>Expense sync status.</summary>
    /// <seealso cref="ExpensesSyncRequestSyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }
}
