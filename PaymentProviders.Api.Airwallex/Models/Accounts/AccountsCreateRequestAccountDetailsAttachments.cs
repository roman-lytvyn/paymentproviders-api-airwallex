using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Supplementary files gathered during onboarding. May contain supplementary materials for BusinessEntity and BusinessPersons (UBO, etc).</summary>
public class AccountsCreateRequestAccountDetailsAttachments
{
    /// <summary>Additional files.</summary>
    [JsonProperty("additional_files")]
    public List<AccountsCreateRequestAccountDetailsAttachmentsAdditionalFilesItem>? AdditionalFiles { get; set; }
}
