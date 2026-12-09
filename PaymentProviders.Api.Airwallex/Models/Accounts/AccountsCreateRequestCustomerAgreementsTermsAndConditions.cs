using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Terms and conditions between Airwallex and the account holder.</summary>
public class AccountsCreateRequestCustomerAgreementsTermsAndConditions
{
    /// <summary>The timestamp marking when the account representative agreed to their service agreement in ISO 8601 format.</summary>
    [JsonProperty("agreed_at")]
    public string? AgreedAt { get; set; }

    /// <summary>Client device information applicable when agreement is accepted. It is recommended to provide this data for risk analysis.</summary>
    [JsonProperty("device_data")]
    public AccountsCreateRequestCustomerAgreementsTermsAndConditionsDeviceData? DeviceData { get; set; }

    /// <summary>The user’s service type of their agreement. Default to FULL.</summary>
    /// <seealso cref="ServiceAgreementType"/>
    [JsonProperty("service_agreement_type")]
    public string? ServiceAgreementType { get; set; }
}
