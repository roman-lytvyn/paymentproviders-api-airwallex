using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Further actions required in order to proceed with this settlement intent.</summary>
public class SettlementIntentRequirements
{
    /// <summary>Funds have been received that correspond to this PSP settlement intent, but the total amounts do not match.</summary>
    [JsonProperty("matching_psp_settlement_required")]
    public MatchingPspSettlementRequired? MatchingPspSettlementRequired { get; set; }

    /// <summary>PSP settlement deposit reference corresponds to multiple PSP settlement intents.</summary>
    [JsonProperty("reference_disambiguation_required")]
    public ReferenceDisambiguationRequired? ReferenceDisambiguationRequired { get; set; }
}
