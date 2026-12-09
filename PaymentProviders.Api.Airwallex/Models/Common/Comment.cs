using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>User comment or note providing additional context, clarification, or communication related to expenses, reimbursements, or approval workflows. Used for audit trails and collaboration.</summary>
public class Comment
{
    /// <summary>Text body of the comment.</summary>
    [JsonProperty("content")]
    public string? Content { get; set; }

    /// <summary>Email address of the user who created this comment. Used for attribution, notifications, and audit trail tracking.</summary>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
