using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Checkout
{
    /// <summary>The automatic tax status of this checkout.</summary>
    /// <seealso cref="AutomaticTaxStatus"/>
    [JsonProperty("automatic_tax_status")]
    public string? AutomaticTaxStatus { get; set; }

    /// <summary>If set, the hosted checkout page displays a back button which allows customers to cancel the flow and be directed to this URL.</summary>
    [JsonProperty("back_url")]
    public string? BackUrl { get; set; }

    /// <summary>Snapshot of the Billing Customer captured on this Billing Checkout.</summary>
    [JsonProperty("billing_customer")]
    public BillingBillingCustomerSnapshot? BillingCustomer { get; set; }

    /// <summary>ID of the associated billing customer. Billing Checkout will create a new Billing Customer based on information provided during the process, unless an existing billing customer ID was provided when the Billing Checkout was created.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>Time when the Billing Checkout was cancelled.</summary>
    [JsonProperty("cancelled_at")]
    public string? CancelledAt { get; set; }

    /// <summary>The client secret used to initialize the Billing Checkout in <c>EMBEDDED</c> or <c>ELEMENTS</c> <c>ui_mode</c>. Only present when <c>ui_mode</c> is <c>EMBEDDED</c> or <c>ELEMENTS</c>.</summary>
    [JsonProperty("client_secret")]
    public string? ClientSecret { get; set; }

    /// <summary>Time when the Billing Checkout was completed.</summary>
    [JsonProperty("completed_at")]
    public string? CompletedAt { get; set; }

    /// <summary>Time when the Billing Checkout was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The checkout currency in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The prefilled information of the customer. Only applicable when <c>billing_customer_id</c> is not provided. Not applicable in <c>SETUP</c> mode.</summary>
    [JsonProperty("customer_data")]
    public BillingPrefilledCustomerData? CustomerData { get; set; }

    /// <summary>Provides configuration for the Billing Checkout to collect information from customers.</summary>
    [JsonProperty("customer_data_collection")]
    public BillingCustomerDataCollection? CustomerDataCollection { get; set; }

    /// <summary>List of discounts to be applied to the subscription. Discounts of subscription items are applied before subscription discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<DiscountInstruction>? Discounts { get; set; }

    /// <summary>Whether automatic tax is enabled for this checkout. When enabled, the system attempts to calculate taxes for this checkout's invoice automatically.</summary>
    [JsonProperty("enable_automatic_tax")]
    public bool? EnableAutomaticTax { get; set; }

    /// <summary>Time when the Billing Checkout expires.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Configuration for the Airwallex-hosted completion page. Only applicable when <c>ui_mode</c> is <c>HOSTED</c>.</summary>
    [JsonProperty("hosted_completion_page")]
    public BillingHostedCompletionPage? HostedCompletionPage { get; set; }

    /// <summary>ID of the Billing Checkout object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The settings of invoice to be passed to the invoice creation upon completion of the Billing Checkout in <c>PAYMENT</c> mode.</summary>
    [JsonProperty("invoice_data")]
    public BillingInvoiceDataResponse? InvoiceData { get; set; }

    /// <summary>ID of the invoice for the Billing Checkout in <c>PAYMENT</c> mode. Only applicable when the Billing Checkout is in <c>COMPLETED</c> status.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>ID of the legal entity to be used as billing entity, which can be retrieved from the <c>legal_entity_id</c> field in the Retrieve account details API response.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>A list of items the customer is purchasing.</summary>
    [JsonProperty("line_items")]
    public List<CheckoutLineItem>? LineItems { get; set; }

    /// <summary>ID of the linked payment account to collect payment. You can find this ID in the Airwallex web app &gt; Settings &gt; Account details, within the Account Information section.</summary>
    [JsonProperty("linked_payment_account_id")]
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>A code, in IETF language format, that determines the language and formatting displayed to customers on the checkout UI, and can be one of: <c>AUTO</c>, <c>EN</c>, <c>ZH</c>. If set to <c>AUTO</c> the customer's browser locale is used.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The mode of the Billing Checkout object, can be one of: <c>SUBSCRIPTION</c>: Set up subscriptions. <c>PAYMENT</c>: Accept one-off payments.<c>SETUP</c>: Collect payment details to charge your customers later.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>Payment settings of this Billing Checkout.</summary>
    [JsonProperty("payment_options")]
    public CheckoutPaymentOptionsResponse? PaymentOptions { get; set; }

    /// <summary>ID of the Payment Source created when the Billing Checkout is completed.</summary>
    [JsonProperty("payment_source_id")]
    public string? PaymentSourceId { get; set; }

    /// <summary>The URL to redirect your customer back to after they authenticate or cancel their payment on the payment method's app or site, with payment status not confirmed.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The status of the Billing Checkout object, can be one of: <c>ACTIVE</c>: The Billing Checkout is available for the customer to complete a purchase. <c>COMPLETED</c>: The Billing Checkout has been completed. <c>CANCELLED</c>: The Billing Checkout has been cancelled. <c>EXPIRED</c>: The Billing Checkout has expired. The status automatically changes from <c>ACTIVE</c> to <c>EXPIRED</c> after 1 hour if purchase has not been completed.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The settings of subscription to be passed to the subscription creation upon completion of the Billing Checkout in <c>SUBSCRIPTION</c> mode.</summary>
    [JsonProperty("subscription_data")]
    public SubscriptionData? SubscriptionData { get; set; }

    /// <summary>ID of the subscription for the Billing Checkout in <c>SUBSCRIPTION</c> mode. Only applicable when the Billing Checkout is in <c>COMPLETED</c> status.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>The URL the customer will be directed to after the checkout completion.</summary>
    [JsonProperty("success_url")]
    public string? SuccessUrl { get; set; }

    /// <summary>UI configuration for the hosted checkout page.</summary>
    [JsonProperty("ui_options")]
    public CheckoutUiOptions? UiOptions { get; set; }

    /// <summary>The UI mode of the Billing Checkout, can be one of: <c>HOSTED</c>: Customers complete the checkout on an Airwallex-hosted page. <c>EMBEDDED</c>: Embed the checkout UI directly in your website or app. <c>ELEMENTS</c>: Build a custom checkout UI using Airwallex Elements.</summary>
    [JsonProperty("ui_mode")]
    public string? UiMode { get; set; }

    /// <summary>Time when the Billing Checkout was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The URL to the Billing Checkout. The value is only present when the status is <c>ACTIVE</c>.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
