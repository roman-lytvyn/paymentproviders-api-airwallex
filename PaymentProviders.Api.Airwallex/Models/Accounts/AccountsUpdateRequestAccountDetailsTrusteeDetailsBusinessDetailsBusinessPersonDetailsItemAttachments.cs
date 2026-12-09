using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reference to uploaded business person document. (For file upload instructions, refer to 'File Service API'.).</summary>
public class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemAttachments
{
    /// <summary>All personal documents, such as PPTA letter, change or name certificate, or other supporting documents.</summary>
    [JsonProperty("business_person_documents")]
    public List<AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemAttachmentsBusinessPersonDocumentsItem>? BusinessPersonDocuments { get; set; }
}
