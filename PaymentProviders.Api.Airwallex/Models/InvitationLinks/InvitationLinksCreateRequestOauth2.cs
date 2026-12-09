using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>OAuth parameters, if invitation link mode is <c>oauth2</c>.</summary>
public class InvitationLinksCreateRequestOauth2
{
    /// <summary>The platform callback URL redirected to after auth.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }

    /// <summary>This tells the Airwallex authorization server that the platform is initiating a Scale Invitation Link flow with OAuth mode. One of <c>code</c>.</summary>
    [JsonProperty("response_type")]
    public string? ResponseType { get; set; }

    /// <summary>The permissions the platform is requesting from the user.</summary>
    [JsonProperty("scope")]
    public List<string>? Scope { get; set; }

    /// <summary>The platform generates a random string and includes it in the request. It should then check that the same value is returned after the user authorizes the app. Max length is 100 characters.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}
