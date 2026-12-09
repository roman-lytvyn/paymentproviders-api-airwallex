using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsCreateAmendmentRequest
{
    /// <summary>Contact information for the primary contact of the Airwallex specified account.</summary>
    [JsonProperty("primary_contact")]
    public AccountsCreateAmendmentRequestPrimaryContact? PrimaryContact { get; set; }

    /// <summary>Relevant information associated with the store you are applying payment solutions for. For store field validation and error codes, see store detail requirements.</summary>
    [JsonProperty("store_details")]
    public AccountsCreateAmendmentRequestStoreDetails? StoreDetails { get; set; }

    /// <summary>Target of the amendment.</summary>
    /// <seealso cref="Target"/>
    [JsonProperty("target")]
    public string? Target { get; set; }
}
