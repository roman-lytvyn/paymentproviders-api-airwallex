using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Authentication method.</summary>
public class AuthenticationMethod
{
    /// <summary>EMV data.</summary>
    [JsonProperty("emv")]
    public Emv? Emv { get; set; }

    /// <summary>3D-Secure authentication data.</summary>
    [JsonProperty("three_ds")]
    public ThreeDomainSecure? ThreeDs { get; set; }

    /// <summary>The authentication method type. One of <c>CRYPTOGRAM_3DS</c>, <c>PAN_ONLY</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
