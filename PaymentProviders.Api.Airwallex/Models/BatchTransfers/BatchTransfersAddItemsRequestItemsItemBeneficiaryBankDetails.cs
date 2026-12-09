using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Beneficiary's bank account details where the payment will be credited.</summary>
public class BatchTransfersAddItemsRequestItemsItemBeneficiaryBankDetails
{
    /// <summary>Account Currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("account_currency")]
    public string? AccountCurrency { get; set; }

    /// <summary>Account holder name of the beneficiary’s bank account.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>The beneficiary’s account name known in the payment system. This is only supported in some regions and transfer methods. See detailed definitions in the Payouts Product Docs.</summary>
    [JsonProperty("account_name_alias")]
    public string? AccountNameAlias { get; set; }

    /// <summary>Account number, mostly for non-european countries, either account_number or iban should be filled.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Routing code type.</summary>
    [JsonProperty("account_routing_type1")]
    public string? AccountRoutingType1 { get; set; }

    /// <summary>Routing code sub type.</summary>
    [JsonProperty("account_routing_type2")]
    public string? AccountRoutingType2 { get; set; }

    /// <summary>Routing code value.</summary>
    [JsonProperty("account_routing_value1")]
    public string? AccountRoutingValue1 { get; set; }

    /// <summary>Routing code sub type value.</summary>
    [JsonProperty("account_routing_value2")]
    public string? AccountRoutingValue2 { get; set; }

    /// <summary>bank account type.</summary>
    [JsonProperty("bank_account_category")]
    public string? BankAccountCategory { get; set; }

    /// <summary>Specific branch of bank account.</summary>
    [JsonProperty("bank_branch")]
    public string? BankBranch { get; set; }

    /// <summary>Bank country code (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("bank_country_code")]
    public string? BankCountryCode { get; set; }

    /// <summary>Bank name of the beneficiary's bank account.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Bank State.</summary>
    [JsonProperty("bank_state")]
    public string? BankState { get; set; }

    /// <summary>Bank street address.</summary>
    [JsonProperty("bank_street_address")]
    public string? BankStreetAddress { get; set; }

    /// <summary>The mobile number tied to the Beneficiary's bank account.</summary>
    [JsonProperty("binding_mobile_number")]
    public string? BindingMobileNumber { get; set; }

    /// <summary>Fingerprint of current beneficiary's bank account.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    /// <summary>International bank account number, mostly for european countries.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Bank name of the beneficiary's intermediary bank.</summary>
    [JsonProperty("intermediary_bank_name")]
    public string? IntermediaryBankName { get; set; }

    /// <summary>Intermediary bank SWIFT code / BIC,Should contain alphanumeric characters only, Should be a valid and supported SWIFT code / BIC.</summary>
    [JsonProperty("intermediary_bank_swift_code")]
    public string? IntermediaryBankSwiftCode { get; set; }

    /// <summary>Which clearing system should be used for this local bank transfer. Please refer to our payout guide for details about each option. We suggest explicitly specifying this value, however if it's not provided we will select a default (using the specified account routing type and/or what's most often the best option).</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>Bank swift code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}
