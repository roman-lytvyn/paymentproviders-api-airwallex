using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to generate a EGIRO authentication.</summary>
public class LinkedAccountsRefreshRequestEgiro
{
    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="LinkedAccountsRefreshRequestEgiroEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>URL to receive authentication result and display the status.</summary>
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>Customer reference displayed in bank authorization item, with up to 25 characters.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>SWIFT code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}
