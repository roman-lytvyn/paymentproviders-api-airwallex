using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>PaymentDispute reason.</summary>
public class SimulationReasonDetails
{
    /// <summary>PaymentDispute reason description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>PaymentDispute reason code.</summary>
    [JsonProperty("original_code")]
    public string? OriginalCode { get; set; }

    /// <summary>PaymentDispute reason type. Possible values: <c>CREDIT_NOT_PROCESSED</c>, <c>FRAUDULENT</c>, <c>DUPLICATE_CHARGE</c>, <c>PRODUCT_NOT_RECEIVED</c>, <c>PRODUCT_UNACCEPTABLE</c>, <c>UNRECOGNIZED_CHARGE</c>, <c>CANCELLED_PRODUCT</c>, <c>MISREPRESENTATION</c>, <c>COUNTERFEIT_PRODUCT</c>, <c>PROCESSING_ERRORS</c>, <c>AUTHORIZATION</c>, <c>NOT_RECOGNIZED</c>, <c>BANK_REJECTION</c>, <c>FUND_REVERSAL</c>, <c>CONSUMER_DISPUTE</c>, <c>POINT_OF_INTERACTION_ERROR</c> and <c>UNKNOWN</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
