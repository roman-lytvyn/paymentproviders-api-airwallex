using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentMethodsCreateRequest
{
    /// <summary>Apple pay information. This must be provided if <c>type</c> is set to <c>applepay</c>.</summary>
    [JsonProperty("applepay")]
    public PaymentMethodsCreateRequestApplepay? Applepay { get; set; }

    /// <summary>Card information. This must be provided if <c>type</c> is set to <c>card</c>.</summary>
    [JsonProperty("card")]
    public PaymentMethodsCreateRequestCard? Card { get; set; }

    /// <summary>The Customer this Payment Method belongs to. This Payment Method is automatically added to the Customer as one of the available Payment Methods. See Customers API for further details.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Google pay information. This must be provided if <c>type</c> is set to <c>googlepay</c>.</summary>
    [JsonProperty("googlepay")]
    public PaymentMethodsCreateRequestGooglepay? Googlepay { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this Payment Method. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Type of the Payment Method.</summary>
    /// <seealso cref="PaymentMethodsCreateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
