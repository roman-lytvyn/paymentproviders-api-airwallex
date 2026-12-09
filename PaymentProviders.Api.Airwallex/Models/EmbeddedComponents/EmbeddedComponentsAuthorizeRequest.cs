using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class EmbeddedComponentsAuthorizeRequest
{
    /// <summary>A challenge token generated together with the <c>code_verifier</c> by your application with the S256 generation method, which references the Oauth design as described in RFC 7636 Section 4.</summary>
    [JsonProperty("code_challenge")]
    public string? CodeChallenge { get; set; }

    /// <summary>Used for embedded SCA. It's the platform’s identifier for the user, such as a user unique identifier.</summary>
    [JsonProperty("identity")]
    public string? Identity { get; set; }

    /// <summary>The scopes indicate the resources your application is allowed to access. The value should be expressed as a list. Currently supported scopes: * <c>onboarding:write</c>: used by the embedded onboarding component. * <c>transfer:write</c>: used by the embedded payout component and the embedded beneficiary component. * <c>kyb:write</c>: used by the embedded KYB component. * <c>rfi:read</c>: used by the embedded RFI component to view open RFIs. * <c>rfi:write</c>: used by the embedded RFI component to edit and submit responses to RFIs. * <c>sca:read</c>: used by the embedded SCA component to get the context of SCA. * <c>sca:write</c>: used by the embedded SCA component to set up or change the authentication factors of SCA. * <c>tax_form:read</c>: used by the embedded tax form component to get details of tax forms. * <c>tax_form:write</c>: used by the embedded tax form component to create or edit tax forms.</summary>
    [JsonProperty("scope")]
    public List<string>? Scope { get; set; }
}
