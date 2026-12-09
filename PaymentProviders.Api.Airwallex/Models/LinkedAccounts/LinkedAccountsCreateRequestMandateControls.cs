using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Set of characteristics defining the mandate. Controls how Direct Debit can be initiated. Only applicable if mandate type is AU_PAYTO_DEBIT.</summary>
public class LinkedAccountsCreateRequestMandateControls
{
    /// <seealso cref="AmountType"/>
    [JsonProperty("amount_type")]
    public string? AmountType { get; set; }

    /// <summary>End date to expect to be paid from the Linked Account.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>The fixed amount that may be paid from the Linked Account, per transaction.</summary>
    [JsonProperty("fixed_amount_per_transaction")]
    public decimal? FixedAmountPerTransaction { get; set; }

    /// <summary>Maximum amount that may be paid from the Linked Account, per transaction.</summary>
    [JsonProperty("max_amount_per_transaction")]
    public decimal? MaxAmountPerTransaction { get; set; }

    /// <summary>The schedule for recurring transaction cycles. If no schedule is provided, the number of transactions allowed will be unlimited.</summary>
    [JsonProperty("schedule")]
    public LinkedAccountsCreateRequestMandateControlsSchedule? Schedule { get; set; }
}
