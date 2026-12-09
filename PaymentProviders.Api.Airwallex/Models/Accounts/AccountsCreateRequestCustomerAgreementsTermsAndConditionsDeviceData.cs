using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Client device information applicable when agreement is accepted. It is recommended to provide this data for risk analysis.</summary>
public class AccountsCreateRequestCustomerAgreementsTermsAndConditionsDeviceData
{
    /// <summary>The IP address from which the account representative accepted their service agreement.</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>The user agent of the browser from which the account representative accepted their service agreement.</summary>
    [JsonProperty("user_agent")]
    public string? UserAgent { get; set; }
}
