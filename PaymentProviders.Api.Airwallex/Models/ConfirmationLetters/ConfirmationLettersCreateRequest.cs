using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConfirmationLettersCreateRequest
{
    /// <summary>The format of confirmation letter : * <c>STANDARD</c> - this format includes fee info. * <c>NO_FEE_DISPLAY</c> - this format won't display fee info.</summary>
    [JsonProperty("format")]
    public string? Format { get; set; }

    /// <summary>Unique identifier of the deposit or transfer to get confirmation letter.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }
}
