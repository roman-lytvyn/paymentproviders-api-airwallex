using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentMethod
{
    /// <summary>ACH Direct Debit information. Only provided when <c>type</c> is <c>ach_direct_debit</c>.</summary>
    [JsonProperty("ach_direct_debit")]
    public AchDirectDebit? AchDirectDebit { get; set; }

    /// <summary>Apple pay information. Only provided when <c>type</c> is <c>applepay</c>.</summary>
    [JsonProperty("applepay")]
    public Applepay? Applepay { get; set; }

    /// <summary>BACS Direct Debit information. Only provided when <c>type</c> is <c>bacs_direct_debit</c>.</summary>
    [JsonProperty("bacs_direct_debit")]
    public BacsDirectDebit? BacsDirectDebit { get; set; }

    /// <summary>BECS Direct Debit information. Only provided when <c>type</c> is <c>becs_direct_debit</c>.</summary>
    [JsonProperty("becs_direct_debit")]
    public BecsDirectDebit? BecsDirectDebit { get; set; }

    /// <summary>Card information. Only provided when <c>type</c> is <c>card</c>.</summary>
    [JsonProperty("card")]
    public PaymentAcceptanceCard? Card { get; set; }

    /// <summary>Time when the Payment Method was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The Customer this Payment Method belongs to.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>EFT Direct Debit information. Only provided when <c>type</c> is <c>eft_direct_debit</c>.</summary>
    [JsonProperty("eft_direct_debit")]
    public EftDirectDebit? EftDirectDebit { get; set; }

    /// <summary>Google pay information. Only provided when <c>type</c> is <c>googlepay</c>.</summary>
    [JsonProperty("googlepay")]
    public Googlepay? Googlepay { get; set; }

    /// <summary>Unique identifier for the Payment Method.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this Payment Method. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>SEPA Direct Debit information. Only provided when <c>type</c> is <c>sepa_direct_debit</c>.</summary>
    [JsonProperty("sepa_direct_debit")]
    public SepaDirectDebit? SepaDirectDebit { get; set; }

    /// <summary>Status of the Payment Method. One of <c>CREATED</c>, <c>DISABLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Type of the Payment Method. One of <c>card</c>, <c>applepay</c>, <c>googlepay</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>sepa_direct_debit</c>, <c>eft_direct_debit</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Time when the Payment Method was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
