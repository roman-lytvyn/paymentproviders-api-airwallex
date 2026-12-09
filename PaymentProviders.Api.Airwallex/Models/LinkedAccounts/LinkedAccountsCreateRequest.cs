using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountsCreateRequest
{
    /// <summary>Specify an owner unique identifier if verification of the external bank account had already been completed on another Airwallex product. This value should be null unless explicitly agreed upon with your Account Manager.</summary>
    [JsonProperty("account_owner_identifier")]
    public string? AccountOwnerIdentifier { get; set; }

    /// <summary>Australia bank information.</summary>
    [JsonProperty("au_bank")]
    public LinkedAccountsCreateRequestAuBank? AuBank { get; set; }

    /// <summary>Australia NPP PayID information.</summary>
    [JsonProperty("au_payid")]
    public LinkedAccountsCreateRequestAuPayid? AuPayid { get; set; }

    /// <summary>Canada bank information.</summary>
    [JsonProperty("ca_bank")]
    public LinkedAccountsCreateRequestCaBank? CaBank { get; set; }

    /// <summary>Required information to verify a Linked Account with EGIRO authentication, which could be parsed from the EGIRO redirect url.</summary>
    [JsonProperty("egiro")]
    public LinkedAccountsCreateRequestEgiro? Egiro { get; set; }

    /// <summary>Europe bank information.</summary>
    [JsonProperty("eu_bank")]
    public LinkedAccountsCreateRequestEuBank? EuBank { get; set; }

    /// <summary>Great Britain bank information.</summary>
    [JsonProperty("gb_bank")]
    public LinkedAccountsCreateRequestGbBank? GbBank { get; set; }

    /// <summary>Hong Kong bank information.</summary>
    [JsonProperty("hk_bank")]
    public LinkedAccountsCreateRequestHkBank? HkBank { get; set; }

    /// <summary>Details about the mandate for authorizing direct debits. Enter null if no mandate is signed.</summary>
    [JsonProperty("mandate")]
    public LinkedAccountsCreateRequestMandate? Mandate { get; set; }

    /// <summary>New Zealand bank information.</summary>
    [JsonProperty("nz_bank")]
    public LinkedAccountsCreateRequestNzBank? NzBank { get; set; }

    /// <summary>Required information to verify a Linked Account with Plaid authentication, which could be parsed from the Plaid Modal onSuccess callback.</summary>
    [JsonProperty("plaid")]
    public LinkedAccountsCreateRequestPlaid? Plaid { get; set; }

    /// <summary>Type of verification used to link your external account.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestPreferredVerificationType"/>
    [JsonProperty("preferred_verification_type")]
    public string? PreferredVerificationType { get; set; }

    /// <summary>Unique request identifier.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Singapore bank information.</summary>
    [JsonProperty("sg_bank")]
    public LinkedAccountsCreateRequestSgBank? SgBank { get; set; }

    /// <summary>Required information to verify a Linked Account with Truelayer authentication, which could be parsed from the Truelayer onSuccess callback url.</summary>
    [JsonProperty("truelayer")]
    public LinkedAccountsCreateRequestTruelayer? Truelayer { get; set; }

    /// <summary>Type of Linked Account.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>United States bank information.</summary>
    [JsonProperty("us_bank")]
    public LinkedAccountsCreateRequestUsBank? UsBank { get; set; }
}
