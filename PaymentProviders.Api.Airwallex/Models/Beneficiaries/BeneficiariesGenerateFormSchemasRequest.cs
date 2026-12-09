using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Condition map specified in the request defines the schema. If <c>type</c> is omitted, the bank account form schema is returned. Set <c>type</c> to select a digital wallet, card, or stablecoin wallet form schema. For stablecoin wallets, <c>entity_type</c> is also required. Other parameters can be supplied as the form is completed to retrieve the matching fields.</summary>
public class BeneficiariesGenerateFormSchemasRequest
{
    /// <summary>Type of the beneficiary, indicating the type of account or method through which the beneficiary receives funds, i.e., <c>BANK_ACCOUNT</c>, <c>DIGITAL_WALLET</c>, <c>CARD</c>, <c>STABLECOIN_WALLET</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Entity type of the beneficiary, i.e., <c>COMPANY</c>, <c>PERSONAL</c>.</summary>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>Bank country code (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("bank_country_code")]
    public string? BankCountryCode { get; set; }

    /// <summary>Account currency (3-letter ISO 4217 currency code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("account_currency")]
    public string? AccountCurrency { get; set; }

    /// <summary>Transfer method, i.e., <c>SWIFT</c>, <c>LOCAL</c>.</summary>
    [JsonProperty("transfer_method")]
    public string? TransferMethod { get; set; }

    /// <summary>Local clearing systems are available for selection when making local transfers to the following countries and currencies: US USD, AU AUD, HK HKD, HK USD, HK CNY, SG SGD. Without specification, it will be set to the default value. To learn more, please visit: https://www.airwallex.com/guides/payout.</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>Service provider of the beneficiary's digital wallet.</summary>
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
