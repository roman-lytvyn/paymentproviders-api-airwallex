using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Detailed information about the Terminal.</summary>
public class Terminal
{
    /// <summary>The terminal admin password status - ACTIVE: The terminal admin password is active. - LOCKED: The terminal admin password is locked. - RESET_REQUESTED: The terminal admin password requires reset.</summary>
    [JsonProperty("admin_password_status")]
    public string? AdminPasswordStatus { get; set; }

    /// <summary>Account identifier of the connected account.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Terminal unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Model of the Terminal, possible values are <c>morefun_m90</c>.</summary>
    [JsonProperty("model")]
    public string? Model { get; set; }

    /// <summary>Nickname of the Terminal.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>The terminal refund password status - ACTIVE: The terminal refund password is active. - LOCKED: The terminal refund password is locked. - RESET_REQUESTED: The terminal refund password requires reset. - OPT_OUT: The terminal refund password is opted out.</summary>
    [JsonProperty("refund_password_status")]
    public string? RefundPasswordStatus { get; set; }

    /// <summary>Serial number of the Terminal.</summary>
    [JsonProperty("serial_number")]
    public string? SerialNumber { get; set; }

    /// <summary>Operational status of the Terminal - ACTIVE: The Terminal is activated and ready to use. - INACTIVE: The Terminal is deactivated for any reason. - TERMINATED: The Terminal is terminated and can't be used anymore.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
