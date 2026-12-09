using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card.</summary>
public class BusinessIdentifications
{
    /// <summary>Required when identifications is provided. Details of the primary identification.</summary>
    [JsonProperty("primary")]
    public BusinessIdentification? Primary { get; set; }

    /// <summary>Details of the secondary identity verification.</summary>
    [JsonProperty("secondary")]
    public BusinessIdentification? Secondary { get; set; }
}
