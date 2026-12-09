using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequestAccountDetailsStoreDetailsStorePhotosItem
{
    /// <summary>All relevant store photos, if more than 1 physical store, provide one photo of each.</summary>
    [JsonProperty("file_id")]
    public string? FileId { get; set; }
}
