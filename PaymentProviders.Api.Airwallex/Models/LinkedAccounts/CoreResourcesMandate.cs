using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CoreResourcesMandate
{
    /// <summary>Timestamp of the mandate signing.</summary>
    [JsonProperty("accepted_at")]
    public string? AcceptedAt { get; set; }

    /// <summary>Address of the signatory.</summary>
    [JsonProperty("address")]
    public CoreResourcesAddress? Address { get; set; }

    /// <summary>Set of characteristics defining the mandate. Controls how Direct Debit can be initiated. Only applicable if mandate type is AU_PAYTO_DEBIT.</summary>
    [JsonProperty("controls")]
    public MandateTransactionControl? Controls { get; set; }

    /// <summary>Email of the signatory. A pdf copy of the mandate will be shared to this address. Required if you are not reusing mandate.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>It is useful for GB linked accounts only. The reference that was used during creation.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Name of the signatory of this mandate. This should be the external account owner. Required if you are not reusing mandate.</summary>
    [JsonProperty("signatory")]
    public string? Signatory { get; set; }

    /// <summary>Status of the mandate.</summary>
    /// <seealso cref="CoreResourcesMandateStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Type of the source of your funds.</summary>
    /// <seealso cref="CoreResourcesMandateType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Version of the mandate signed. Required if you are not reusing mandate.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }
}
