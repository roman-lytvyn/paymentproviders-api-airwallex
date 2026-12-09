using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reference to uploaded identification document. (For file upload instructions, refer to 'File Service API'.).</summary>
public class AccountsCreateRequestAccountDetailsTrusteeDetailsIndividualDetailsItemAttachments
{
    /// <summary>Identity files.</summary>
    [JsonProperty("identity_files")]
    public List<AccountsCreateRequestAccountDetailsTrusteeDetailsIndividualDetailsItemAttachmentsIdentityFilesItem>? IdentityFiles { get; set; }
}
