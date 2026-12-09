using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The funding information for this conversion. By default (when the funding object is not specified), conversions will source funds from the wallet.</summary>
public class ConversionCreateRequestFundingSource
{
    /// <summary>The type of deposit you would like to create. If not specified, it will default to DIRECT_DEBIT.</summary>
    /// <seealso cref="ConversionCreateRequestFundingSourceDebitType"/>
    [JsonProperty("debit_type")]
    public string? DebitType { get; set; }

    /// <summary>The funding source unique identifier only supports Linked Accounts. Please provide the unique identifier of your Linked Account as returned in Create a Linked Account. Note that if not specified, the funding source will default to your Wallet.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
