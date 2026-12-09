using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reference to uploaded identification document. (For file upload instructions, refer to 'File Service API'.).</summary>
public class AccountsUpdateRequestAccountDetailsTrusteeDetailsIndividualDetailsItemAttachments
{
    /// <summary>Identity files.</summary>
    [JsonProperty("identity_files")]
    public List<AccountsUpdateRequestAccountDetailsTrusteeDetailsIndividualDetailsItemAttachmentsIdentityFilesItem>? IdentityFiles { get; set; }
}
