using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsConfirmRequestPaymentMethodPaytoBsb
{
    /// <summary>The account name.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>4-9 digits number to identify a bank account in Australia.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>6-digit Bank-State-Branch number.</summary>
    [JsonProperty("bsb_number")]
    public string? BsbNumber { get; set; }
}
