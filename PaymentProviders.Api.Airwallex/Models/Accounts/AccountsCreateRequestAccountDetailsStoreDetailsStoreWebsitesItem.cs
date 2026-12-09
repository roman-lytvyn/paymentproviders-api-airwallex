using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsCreateRequestAccountDetailsStoreDetailsStoreWebsitesItem
{
    /// <summary>Url of the store websites, including online store, marketplace stores, app-store links or other relevant websites.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
