using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Further information required in order to proceed with this account.</summary>
public class SimulationAccountRequirement
{
    /// <summary>Agreement to terms and conditions required, only if account is submitted without having agreed.</summary>
    [JsonProperty("agreement_to_terms_and_conditions_required")]
    public SimulationAgreementToTermsAndConditionsRequired? AgreementToTermsAndConditionsRequired { get; set; }

    /// <summary>Any other requirements.</summary>
    [JsonProperty("other")]
    public List<SimulationOtherRequirement>? Other { get; set; }

    /// <summary>File id of the photo file, only required if facial liveness check failed.</summary>
    [JsonProperty("photo_file_id_required")]
    public SimulationPhotoFileRequirement? PhotoFileIdRequired { get; set; }

    /// <summary>Photo of user holding their id, only required if document face matching failed.</summary>
    [JsonProperty("photo_holding_id_required")]
    public List<SimulationPhotoHoldingIdRequired>? PhotoHoldingIdRequired { get; set; }

    /// <summary>The primary form of identification, only required if document verification failed.</summary>
    [JsonProperty("primary_identification_required")]
    public List<SimulationIdRequirement>? PrimaryIdentificationRequired { get; set; }

    /// <summary>An explanation for why you are creating a second account, only required if one already exists.</summary>
    [JsonProperty("reason_for_duplicate_account_required")]
    public List<SimulationReasonForDuplicateAccountRequired>? ReasonForDuplicateAccountRequired { get; set; }

    /// <summary>A secondary form of identification, only required if otherwise provided identification is insufficient to proceed.</summary>
    [JsonProperty("secondary_identification_required")]
    public List<SimulationIdRequirement>? SecondaryIdentificationRequired { get; set; }
}
