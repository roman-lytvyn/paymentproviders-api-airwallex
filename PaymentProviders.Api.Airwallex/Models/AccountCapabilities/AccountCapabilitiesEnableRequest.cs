using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountCapabilitiesEnableRequest
{
    /// <summary>Whether enroll SME program.</summary>
    [JsonProperty("enroll_sme_program")]
    public bool? EnrollSmeProgram { get; set; }

    /// <summary>A unique identifier of the requested capability.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Declarant info as business.</summary>
    [JsonProperty("business_declarant_info")]
    public AccountCapabilitiesEnableRequestBusinessDeclarantInfo? BusinessDeclarantInfo { get; set; }

    /// <summary>The type of entity of your declarant, one of <c>INDIVIDUAL</c>, <c>BUSINESS</c>.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>Declarant info as an individual.</summary>
    [JsonProperty("individual_declarant_info")]
    public AccountCapabilitiesEnableRequestIndividualDeclarantInfo? IndividualDeclarantInfo { get; set; }
}
