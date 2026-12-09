using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DepositsCreateRequest
{
    /// <summary>The amount of this deposit.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The <c>currency</c> (3-letter ISO-4217 code) of this deposit.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The type of deposit you would like to create. If not specified, it will default to DIRECT_DEBIT.</summary>
    /// <seealso cref="DepositsCreateRequestDepositType"/>
    [JsonProperty("deposit_type")]
    public string? DepositType { get; set; }

    /// <summary>The unique identifier of your Linked Account or Funding Source.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>A user specified reference that will be displayed to the bank account owner on the bank statement. 1-10 characters long for USD, 1-18 characters long for AUD.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Unique request identifier specified in the request. Should be valid UUID.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
