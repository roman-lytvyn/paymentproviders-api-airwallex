using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BillingCheckoutsCreateRequest
{
    /// <summary>If set, the hosted checkout page displays a back button which allows customers to cancel the flow and be directed to this URL.</summary>
    [JsonProperty("back_url")]
    public string? BackUrl { get; set; }

    /// <summary>ID of the billing customer to reference the Billing Checkout. The customer's profile will be used to prefill the email, name, billing address and tax identification number during the checkout process. If provided, the customer can either choose a saved payment source for this checkout, or checkout a new payment method. Required in <c>SETUP</c> mode.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>The checkout currency in 3-letter ISO-4217 format. Required in <c>SETUP</c> mode.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The prefilled information of the customer. Only applicable when <c>billing_customer_id</c> is not provided. Not applicable in <c>SETUP</c> mode.</summary>
    [JsonProperty("customer_data")]
    public BillingCheckoutsCreateRequestCustomerData? CustomerData { get; set; }

    /// <summary>Provides configuration for the Billing Checkout to collect information from customers.</summary>
    [JsonProperty("customer_data_collection")]
    public BillingCheckoutsCreateRequestCustomerDataCollection? CustomerDataCollection { get; set; }

    /// <summary>List of discounts to be applied to the subscription. Discounts of subscription items are applied before subscription discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<BillingCheckoutsCreateRequestDiscountsItem>? Discounts { get; set; }

    /// <summary>Whether automatic tax is enabled for this checkout. When enabled, the system attempts to calculate taxes for this checkout's invoice automatically. Defaults to <c>false</c>.</summary>
    [JsonProperty("enable_automatic_tax")]
    public bool? EnableAutomaticTax { get; set; }

    /// <summary>Configuration for the Airwallex-hosted completion page. Only applicable when <c>ui_mode</c> is <c>HOSTED</c>.</summary>
    [JsonProperty("hosted_completion_page")]
    public BillingCheckoutsCreateRequestHostedCompletionPage? HostedCompletionPage { get; set; }

    /// <summary>The settings of invoice to be passed to the invoice creation upon completion of the Billing Checkout in <c>PAYMENT</c> mode.</summary>
    [JsonProperty("invoice_data")]
    public BillingCheckoutsCreateRequestInvoiceData? InvoiceData { get; set; }

    /// <summary>ID of the legal entity to be used as billing entity. You can find this ID in the Airwallex web app &gt; Settings. Required if you have more than 1 entity in your organisation.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>A list of items the customer is purchasing. Required when the mode is <c>SUBSCRIPTION</c> or <c>PAYMENT</c>. Not applicable when the mode is <c>SETUP</c>. For <c>SUBSCRIPTION</c> mode, all the line items must have a recurring Price or Rate Card Version. For <c>PAYMENT</c> mode, all the line items must have a non-recurring Price.</summary>
    [JsonProperty("line_items")]
    public List<BillingCheckoutsCreateRequestLineItemsItem>? LineItems { get; set; }

    /// <summary>ID of the linked payment account to collect payment. You can find this ID in the Airwallex web app &gt; Settings &gt; Account details, within the Account Information section. Required if you have more than 1 payment account in your organisation.</summary>
    [JsonProperty("linked_payment_account_id")]
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>A code, in IETF language format, that determines the language and formatting displayed to customers on the checkout UI, and can be one of: <c>AUTO</c>, <c>EN</c>, <c>ZH</c>. If set to <c>AUTO</c> the customer's browser locale is used.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The mode of the Billing Checkout object, can be one of: <c>SUBSCRIPTION</c>: Set up subscriptions. <c>PAYMENT</c>: Accept one-off payments. <c>SETUP</c>: Collect payment details to charge your customers later.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>Payment settings of this Billing Checkout.</summary>
    [JsonProperty("payment_options")]
    public BillingCheckoutsCreateRequestPaymentOptions? PaymentOptions { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>URL to redirect your customer to after they authenticate or cancel their payment on the payment method's app or website. Returning to this URL does not confirm the payment status.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The settings of subscription to be passed to the subscription creation upon completion of the Billing Checkout in <c>SUBSCRIPTION</c> mode.</summary>
    [JsonProperty("subscription_data")]
    public BillingCheckoutsCreateRequestSubscriptionData? SubscriptionData { get; set; }

    /// <summary>The URL the customer will be directed to after the checkout completion.</summary>
    [JsonProperty("success_url")]
    public string? SuccessUrl { get; set; }

    /// <summary>UI configuration for the hosted checkout page.</summary>
    [JsonProperty("ui_options")]
    public BillingCheckoutsCreateRequestUiOptions? UiOptions { get; set; }

    /// <summary>The UI mode of the Billing Checkout, can be one of: <c>HOSTED</c>: Customers complete the checkout on an Airwallex-hosted page. <c>EMBEDDED</c>: Embed the checkout UI directly in your website or app. <c>ELEMENTS</c>: Build a custom checkout UI using Airwallex Elements. Defaults to <c>HOSTED</c> if not specified.</summary>
    [JsonProperty("ui_mode")]
    public string? UiMode { get; set; }
}
