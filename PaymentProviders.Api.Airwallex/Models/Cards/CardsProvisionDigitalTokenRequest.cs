using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardsProvisionDigitalTokenRequest
{
    /// <summary>Digital wallet type.</summary>
    /// <seealso cref="CardsProvisionDigitalTokenRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Required when <c>type</c> is <c>apple_pay</c>. Device certificate chain from the Apple Wallet (PassKit) provisioning request, leaf certificate first.</summary>
    [JsonProperty("device_certs")]
    public List<string>? DeviceCerts { get; set; }

    /// <summary>Required when <c>type</c> is <c>apple_pay</c>. One-time nonce supplied by Apple PassKit.</summary>
    [JsonProperty("nonce")]
    public string? Nonce { get; set; }

    /// <summary>Required when <c>type</c> is <c>apple_pay</c>. Signature over the nonce, supplied by Apple PassKit.</summary>
    [JsonProperty("nonce_signature")]
    public string? NonceSignature { get; set; }

    /// <summary>Required when <c>type</c> is <c>google_pay</c> or <c>samsung_pay</c>. Identifier for the wallet account holder, provided by the wallet SDK.</summary>
    [JsonProperty("client_customer_id")]
    public string? ClientCustomerId { get; set; }

    /// <summary>Required when <c>type</c> is <c>google_pay</c> or <c>samsung_pay</c>. Stable device identifier provided by the wallet SDK.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Optional. Used for push provisioning with Google Pay.</summary>
    [JsonProperty("server_session_id")]
    public string? ServerSessionId { get; set; }
}
