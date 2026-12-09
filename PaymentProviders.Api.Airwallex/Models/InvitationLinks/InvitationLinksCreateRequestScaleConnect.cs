using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Scale connect parameters, if invitation link mode is <c>scale_connect</c>.</summary>
public class InvitationLinksCreateRequestScaleConnect
{
    /// <summary>The platform callback URL redirected to after scale connect.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }
}
