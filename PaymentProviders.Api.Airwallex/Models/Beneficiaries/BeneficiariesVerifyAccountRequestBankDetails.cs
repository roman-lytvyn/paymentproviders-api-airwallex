using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Beneficiary's bank account details where the payment will be credited.</summary>
public class BeneficiariesVerifyAccountRequestBankDetails
{
    /// <summary>Account holder name of the beneficiary’s bank account.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Account number, mostly for non-european countries, either account_number or iban should be filled.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Routing code type.</summary>
    [JsonProperty("account_routing_type1")]
    public string? AccountRoutingType1 { get; set; }

    /// <summary>Routing code value.</summary>
    [JsonProperty("account_routing_value1")]
    public string? AccountRoutingValue1 { get; set; }

    /// <summary>Bank country code (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("bank_country_code")]
    public string? BankCountryCode { get; set; }

    /// <summary>International bank account number, mostly for european countries.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Which clearing system should be used for this local bank transfer. Please refer to our payout guide for details about each option. We suggest explicitly specifying this value, however if it's not provided we will select a default (using the specified account routing type and/or what's most often the best option).</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>Bank swift code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}
