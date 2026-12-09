using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedRequestsForInformationCreateRfiRequestQuestionsItemSourcesItem
{
    /// <summary>Unique identifier for the source.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The type of the source. Valid values depend on the RFI type:: - <c>KYC</c>/<c>KYC_ONGOING</c>: <c>PERSON</c> - <c>CARDHOLDER</c>: <c>CARDHOLDER</c> - <c>MERCHANT_RISK</c>: <c>PAYMENT_INTENT</c> - <c>TRANSACTION</c>: <c>CHARGE</c>, <c>CONNECTED_ACCOUNT_TRANSFER</c>, <c>DIRECT_DEBIT</c>, <c>DEPOSIT</c>, <c>TRANSFER</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
