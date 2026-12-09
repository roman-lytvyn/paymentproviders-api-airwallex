using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PayersSchemaRequest
{
    /// <summary>The partial payer creation request. Any subset of fields can be supplied, starting at an empty object (<c>{}</c>).</summary>
    [JsonProperty("create_payer_request")]
    public PayersSchemaRequestCreatePayerRequest? CreatePayerRequest { get; set; }

    /// <summary>Whether to use relaxed validation (manual resolution of missing/invalid fields). This feature is only available to some accounts.</summary>
    [JsonProperty("relaxed_validation")]
    public string? RelaxedValidation { get; set; }

    /// <summary>Whether payer address will be specified using a single full address field, or individual address component fields. This feature is only available to some accounts.</summary>
    [JsonProperty("use_payer_full_address")]
    public string? UsePayerFullAddress { get; set; }
}
