using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsCreateRequestAccountDetailsStoreDetailsFinancialStatementsItem
{
    /// <summary>Unique identifier of file as provided in the response from the File Service API.</summary>
    [JsonProperty("file_id")]
    public string? FileId { get; set; }
}
