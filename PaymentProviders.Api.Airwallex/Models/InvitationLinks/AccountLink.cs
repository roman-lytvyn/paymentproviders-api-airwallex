using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountLink
{
    /// <summary>Invite Airwallex account Id.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Time the account link was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time the account link will expire.</summary>
    [JsonProperty("expire_at")]
    public string? ExpireAt { get; set; }

    /// <summary>Airwallex account link unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The identifier that the platform uses to identify a merchant, usually a unique merchant identifier. In oauth2 mode, identifier will be included in the query parameter when redirecting a user back to the client's redirect_uri. Max length is 1000 characters.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>A set of key-value pairs that you can attach to an Account object. This can be useful for storing additional information about the account in a structured format. You can specify up to 5 keys, with key names up to 20 characters long and values up to 150 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Invitation link mode.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>OAuth parameters, if invitation link mode is <c>oauth2</c>.</summary>
    [JsonProperty("oauth2")]
    public OauthReq? Oauth2 { get; set; }

    /// <summary>Data pre-filled by platform during new user signup.</summary>
    [JsonProperty("prefilled_formdata")]
    public List<PrefilledFormData>? PrefilledFormdata { get; set; }

    /// <summary>Scale connect parameters, if invitation link mode is <c>scale_connect</c>.</summary>
    [JsonProperty("scale_connect")]
    public ConnectReq? ScaleConnect { get; set; }

    /// <summary>URL provided by Airwallex for the end user to use in order to complete their OAuth 2.0 authorization.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
