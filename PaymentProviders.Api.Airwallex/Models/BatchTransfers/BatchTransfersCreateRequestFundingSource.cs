using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specify funding source for the batch. If not set, default is wallet.</summary>
public class BatchTransfersCreateRequestFundingSource
{
    /// <summary>The type of deposit you would like to create, either DIRECT_DEBIT or FASTER_DIRECT_DEBIT. If not specified, it will default to DIRECT_DEBIT.</summary>
    [JsonProperty("deposit_type")]
    public string? DepositType { get; set; }

    /// <summary>The funding source unique identifier only supports Linked Accounts. Please provide the unique identifier of your Linked Account as returned in Create a Linked Account. Note that if not specified, the funding source will default to your Wallet.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A user specified reference that will be displayed to the Direct Debit bank account owner on the bank statement.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
