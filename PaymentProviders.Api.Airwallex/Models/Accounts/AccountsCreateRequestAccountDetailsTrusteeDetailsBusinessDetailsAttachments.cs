using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reference to uploaded files of business documentation. (For file upload instructions, refer to 'File Service API'.).</summary>
public class AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsAttachments
{
    /// <summary>All business documents, such as incorporation certificates, ownershipship structure, and other relevant documentation.</summary>
    [JsonProperty("business_documents")]
    public List<AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsAttachmentsBusinessDocumentsItem>? BusinessDocuments { get; set; }
}
