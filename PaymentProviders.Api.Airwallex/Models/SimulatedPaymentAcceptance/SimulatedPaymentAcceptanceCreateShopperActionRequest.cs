using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedPaymentAcceptanceCreateShopperActionRequest
{
    /// <summary>The url with which shoppers actions will be simulated after redirection. Usually obtained from the response of Confirm a PaymentIntent and Verify a PaymentConsent.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
