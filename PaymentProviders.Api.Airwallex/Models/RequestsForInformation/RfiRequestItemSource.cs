using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RfiRequestItemSource
{
    /// <summary>Unique identifier for the source.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Information for <c>PERSON</c> source.</summary>
    [JsonProperty("person")]
    public RfiRequestItemSourcePerson? Person { get; set; }

    /// <summary>The type of the source. Type of values and their corresponding API: - <c>PERSON</c>: Get account by ID - <c>BUSINESS</c>: match <c>account_details.business_person_details.person_id</c> with the source id - <c>INDIVIDUAL</c>: match <c>account_details.individual_details.person_id</c> with the source id - If there is no matched person on your account, this indicates that Airwallex has introduced a new individual during the review process. Once verification is complete, this person will be added to your account. - <c>CARDHOLDER</c>: Get cardholder details - <c>PAYMENT_INTENT</c>: Retrieve a PaymentIntent For <c>TRANSACTION</c> RFI: - <c>CHARGE</c>: Get a charge by ID - <c>CONNECTED_ACCOUNT_TRANSFER</c>: Get a connected account transfer by ID - <c>DIRECT_DEBIT</c>: Get direct debit by ID - <c>DEPOSIT</c>: Get a deposit by ID - <c>TRANSFER</c>: Get a transfer by ID.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
