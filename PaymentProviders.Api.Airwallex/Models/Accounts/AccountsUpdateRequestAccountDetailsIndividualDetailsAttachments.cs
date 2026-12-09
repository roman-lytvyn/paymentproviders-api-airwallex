using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reference to uploaded identification document.</summary>
public class AccountsUpdateRequestAccountDetailsIndividualDetailsAttachments
{
    /// <summary>Identity files for individual accounts.</summary>
    [JsonProperty("individual_documents")]
    public List<AccountsUpdateRequestAccountDetailsIndividualDetailsAttachmentsIndividualDocumentsItem>? IndividualDocuments { get; set; }
}
