using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Relevant information associated with the store you are applying payment solutions for. For store field validation and error codes, see store detail requirements.</summary>
public class AccountsCreateRequestAccountDetailsStoreDetails
{
    /// <summary>Percentage of products or services provided to international customers residing outside of where your business's registered.</summary>
    [JsonProperty("cross_border_transaction_percent")]
    public string? CrossBorderTransactionPercent { get; set; }

    /// <summary>Average dispute rate (percentage of total successful payments that are claimed as disputed charges by card schemes) of your store in the past three months.</summary>
    [JsonProperty("dispute_percent")]
    public string? DisputePercent { get; set; }

    /// <summary>Total number of staff in all stores.</summary>
    [JsonProperty("employee_size")]
    public long? EmployeeSize { get; set; }

    /// <summary>Your store's anticipated volume of transactions in the next 12 months with Airwallex.</summary>
    [JsonProperty("estimated_transaction_volume")]
    public AccountsCreateRequestAccountDetailsStoreDetailsEstimatedTransactionVolume? EstimatedTransactionVolume { get; set; }

    /// <summary>Additional documents about your store's financials.</summary>
    [JsonProperty("financial_statements")]
    public List<AccountsCreateRequestAccountDetailsStoreDetailsFinancialStatementsItem>? FinancialStatements { get; set; }

    /// <summary>Number of days your customers will typically need to wait to receive their goods or services after paying for their orders.</summary>
    [JsonProperty("fulfillment_days")]
    public long? FulfillmentDays { get; set; }

    /// <summary>The code of the industry category most aligned with your store. Please navigate to the 'Supporting Services' &gt; 'Reference Data' &gt; 'Industry categories' section for an endpoint to pull a tree of categories.</summary>
    [JsonProperty("industry_code")]
    public string? IndustryCode { get; set; }

    /// <summary>Current or desired MCC for your store.</summary>
    [JsonProperty("mcc")]
    public string? Mcc { get; set; }

    /// <summary>The model of which our customers pay for their orders. Refer to https://www.airwallex.com/docs/payments/about-airwallex-payments/choose-your-payments-solution#what-is-your-payments-use-case One or more of <c>ONLINE_CHECKOUT</c>, <c>INVOICES_OR_CUSTOM_ORDER_LINKS</c>, <c>IN_PERSON</c>.</summary>
    /// <seealso cref="OperatingModels"/>
    [JsonProperty("operating_models")]
    public List<string>? OperatingModels { get; set; }

    /// <summary>Anticipated transaction volume split by payment methods.</summary>
    [JsonProperty("payment_distribution")]
    public List<AccountsCreateRequestAccountDetailsStoreDetailsPaymentDistributionItem>? PaymentDistribution { get; set; }

    /// <summary>Average refund rate (percentage of total successful payments that are refunded to your customers) of your store in the past three months.</summary>
    [JsonProperty("refund_percent")]
    public string? RefundPercent { get; set; }

    /// <summary>List of country codes where products are sold.</summary>
    [JsonProperty("selling_to_country_codes")]
    public List<string>? SellingToCountryCodes { get; set; }

    /// <summary>List of country codes from which goods are shipped.</summary>
    [JsonProperty("shipping_from_country_codes")]
    public List<string>? ShippingFromCountryCodes { get; set; }

    /// <summary>Physical address of the store.</summary>
    [JsonProperty("store_address")]
    public AccountsCreateRequestAccountDetailsStoreDetailsStoreAddress? StoreAddress { get; set; }

    /// <summary>Free text description of your store's goods or services offerings. Max length is 500 characters.</summary>
    [JsonProperty("store_description")]
    public string? StoreDescription { get; set; }

    /// <summary>The trading name your store is operating as. This name will also appear on the receipts to your customers.</summary>
    [JsonProperty("store_name")]
    public string? StoreName { get; set; }

    /// <summary>Store photos of shop front clearly displaying the company name or photo of building entrance as well as directory with company name listed.</summary>
    [JsonProperty("store_photos")]
    public List<AccountsCreateRequestAccountDetailsStoreDetailsStorePhotosItem>? StorePhotos { get; set; }

    /// <summary>All websites associated with the store you are applying payment solutions for. They must be in the same industry selling the same or similar goods and services, otherwise you will need to submit another application as a different store.</summary>
    [JsonProperty("store_websites")]
    public List<AccountsCreateRequestAccountDetailsStoreDetailsStoreWebsitesItem>? StoreWebsites { get; set; }
}
