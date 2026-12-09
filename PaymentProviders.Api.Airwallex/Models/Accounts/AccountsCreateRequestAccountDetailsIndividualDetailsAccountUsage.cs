using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information on how the account will be used, such as sending/receiving countries and monthly volume.</summary>
public class AccountsCreateRequestAccountDetailsIndividualDetailsAccountUsage
{
    /// <summary>Ways in which the account will use Airwallex borderless cards. <c>GENERAL_EXPENSES</c>, <c>BUSINESS_EXPENSES</c>, <c>EDUCATION</c>, <c>TRAVEL_TRANSPORT</c>, <c>INSURANCE</c>, <c>SERVICES</c>, <c>BILLS_UTILITIES</c>, <c>INVESTMENT</c>, <c>FEES_CHARGES</c>, <c>HEALTHCARE</c>, <c>HOUSING</c>, <c>NO_CARD_USAGE</c>.</summary>
    /// <seealso cref="CardUsage"/>
    [JsonProperty("card_usage")]
    public List<string>? CardUsage { get; set; }

    /// <summary>Countries from which the account will be collecting funds. (2-letter ISO 3166-2 country code).</summary>
    [JsonProperty("collection_country_codes")]
    public List<string>? CollectionCountryCodes { get; set; }

    /// <summary>Sources and counterparties from which the account will be collecting funds. <c>ALLOWANCE_FROM_FAMILY</c>, <c>BENEFITS_FROM_STATE</c>, <c>EMPLOYMENT_INCOME</c>, <c>INVESTMENT_INCOME_NONPROPERTY</c>, <c>INCOME_FROM_PROPERTY</c>, <c>INCOME_FROM_MARKETPLLACES</c>, <c>INSURANCE</c>, <c>LOANS</c>, <c>SAVINGS</c>, <c>OTHER_THIRD_PARTIES</c>, <c>PAYMENT_REFUNDS</c>.</summary>
    /// <seealso cref="CollectionFrom"/>
    [JsonProperty("collection_from")]
    public List<string>? CollectionFrom { get; set; }

    /// <summary>Estimate of expected monthly transaction volume.</summary>
    [JsonProperty("expected_monthly_transaction_volume")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsAccountUsageExpectedMonthlyTransactionVolume? ExpectedMonthlyTransactionVolume { get; set; }

    /// <summary>Countries to which the account will be paying funds. (2-letter ISO 3166-2 country code).</summary>
    [JsonProperty("payout_country_codes")]
    public List<string>? PayoutCountryCodes { get; set; }

    /// <summary>Beneficiaries and counterparties to which the account will be paying funds. <c>CONNECTED_AWX_ACCOUNT</c>, <c>EDUCATIONAL_INSTITUTIONS</c>, <c>FRIENDS_OR_RELATIVES</c>, <c>MARKETPLACE_PLATFORM</c>, <c>MARKETPLACE_SELLERS</c>, <c>MOBILITY_PLATFORM</c>, <c>OTHER_THIRD_PARTY_INDIVIDUALS</c>, <c>OWN_BANK_ACCOUNT</c>.</summary>
    /// <seealso cref="PayoutTo"/>
    [JsonProperty("payout_to")]
    public List<string>? PayoutTo { get; set; }

    /// <summary>Intended product usage. <c>CREATE_CARDS</c>, <c>MAKE_TRANSFERS</c>, <c>MARKETPLACE_WALLET</c>, <c>MOBILITY_WALLET</c>, <c>OTHERS</c>, <c>PAYROLL_WALLET</c>, <c>RECEIVE_TRANSFERS</c>, <c>TRADE_SECURITIES</c>, <c>TUITION_PAYMENTS</c>.</summary>
    /// <seealso cref="ProductReference"/>
    [JsonProperty("product_reference")]
    public List<string>? ProductReference { get; set; }
}
