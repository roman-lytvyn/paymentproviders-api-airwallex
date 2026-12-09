using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Further actions required in order to proceed with this PSP settlement deposit.</summary>
public class SettlementDepositRequirements
{
    /// <summary>The amount of associated PSP settlement deposits does not match the amount of the PSP settlement intent.</summary>
    [JsonProperty("matching_psp_settlement_required")]
    public MatchingPspSettlementRequired? MatchingPspSettlementRequired { get; set; }

    /// <summary>Awaiting a PSP settlement intent.</summary>
    [JsonProperty("psp_settlement_intent_required")]
    public PspSettlementIntentRequired? PspSettlementIntentRequired { get; set; }

    /// <summary>PSP settlement deposit reference corresponds to multiple PSP settlement intents. Please specify in the PSP settlement intents which PSP settlement deposits correspond to them.</summary>
    [JsonProperty("reference_disambiguation_required")]
    public ReferenceDisambiguationRequired? ReferenceDisambiguationRequired { get; set; }
}
