using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details about the mandate for authorizing direct debits. Enter null if no mandate is signed.</summary>
public class LinkedAccountsCreateRequestMandate
{
    /// <summary>Set of characteristics defining the mandate. Controls how Direct Debit can be initiated. Only applicable if mandate type is AU_PAYTO_DEBIT.</summary>
    [JsonProperty("controls")]
    public LinkedAccountsCreateRequestMandateControls? Controls { get; set; }

    /// <summary>Email of the signatory. A pdf copy of the mandate will be shared to this address. Required if you are not reusing mandate.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Identification document. Required if mandate type is HK_FPS_DEBIT.</summary>
    [JsonProperty("identification_document")]
    public LinkedAccountsCreateRequestMandateIdentificationDocument? IdentificationDocument { get; set; }

    /// <summary>Preferred reference for mandate. We use this value to generate a unique reference (that may be different from the initial value), then register in payment system.</summary>
    [JsonProperty("preferred_reference")]
    public string? PreferredReference { get; set; }

    /// <summary>Reference to the existing mandate in reuse mandate scenario. This value should be null unless explicitly agreed upon with your Account Manager.</summary>
    [JsonProperty("reuse_mandate_reference")]
    public string? ReuseMandateReference { get; set; }

    /// <summary>Name of the signatory of this mandate. This should be the external account owner. Required if you are not reusing mandate.</summary>
    [JsonProperty("signatory")]
    public string? Signatory { get; set; }

    /// <summary>Type of the source of your funds.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestMandateType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Version of the mandate signed. Required if you are not reusing mandate.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }
}
