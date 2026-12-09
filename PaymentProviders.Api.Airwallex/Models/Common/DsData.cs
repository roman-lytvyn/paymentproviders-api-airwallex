using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>3DS data.</summary>
public class DsData
{
    /// <summary>Cardholder Authentication Verification Value. Base64-encoded 28-character string.</summary>
    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    /// <summary>Challenge cancellation reason.</summary>
    [JsonProperty("challenge_cancellation_reason")]
    public string? ChallengeCancellationReason { get; set; }

    /// <summary>Electronic Commerce Indicator. As defined by 3D-Secure. - <c>00</c>: Mastercard variant: Authentication failed. - <c>01</c>: Mastercard variant: Authentication attempted. - <c>02</c>: Mastercard variant: Authentication succeeded. - <c>04</c>: Mastercard variant: Frictionless authentication via data only mode. - <c>05</c>: Authentication succeeded. - <c>06</c>: Authentication attempted. Mastercard variant: Exempted from Strong Customer Authentication. - <c>07</c>: Authentication failed or exempted. Mastercard variant: Recurring transaction successfully authenticated. - <c>null</c>: Not applicable or 3DS authentication was not performed.</summary>
    [JsonProperty("eci")]
    public string? Eci { get; set; }

    /// <summary>Indicates whether the cardholder is enrolled in 3D-Secure. - <c>Y</c>: Cardholder is enrolled. - <c>N</c>: Cardholder is not enrolled. - <c>U</c>: Unable to determine enrollment status. - <c>null</c>: Not applicable or enrollment check was not performed.</summary>
    [JsonProperty("enrolled")]
    public string? Enrolled { get; set; }

    /// <summary>Indicates whether 3DS passed in frictionless flow. - <c>Y</c>: 3DS passed in frictionless flow. - <c>N</c>: 3DS entered challenge flow. - <c>null</c>: Not applicable or 3DS authentication was not performed.</summary>
    [JsonProperty("frictionless")]
    public string? Frictionless { get; set; }

    /// <summary>Indicates whether liability has shifted to the card issuer. - <c>Y</c>: Liability has shifted to the issuer. - <c>N</c>: Liability has not shifted. - <c>null</c>: Not applicable or unable to determine.</summary>
    [JsonProperty("liability_shift_indicator")]
    public string? LiabilityShiftIndicator { get; set; }

    /// <summary>Payment Authentication Response (PARes) status. - <c>Y</c>: Authentication successful. - <c>N</c>: Authentication failed. - <c>U</c>: Authentication could not be performed. - <c>A</c>: Authentication attempted but not completed. - <c>C</c>: Challenge required. - <c>R</c>: Authentication rejected. - <c>null</c>: Not applicable or authentication was not performed.</summary>
    [JsonProperty("pa_res_status")]
    public string? PaResStatus { get; set; }

    /// <summary>3ds version.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <summary>XID</summary>
    [JsonProperty("xid")]
    public string? Xid { get; set; }
}
