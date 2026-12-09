using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Data obtained by the POS terminal from the card and terminal properties.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodCardPresentTerminalInfo
{
    /// <summary>Indicate whether the POS terminal is a mobile POS device. Default is <c>false</c>.</summary>
    [JsonProperty("mobile_device")]
    public bool? MobileDevice { get; set; }

    /// <summary>Describe the capability of the terminal device to accept PIN. - <c>unsupported</c>: Terminal does not have PIN entry capability. - <c>supported</c>: Terminal has PIN entry capability. Except the case suitable for software_based. - <c>software_based</c>: For a mobile POS device, a user can input PIN through software-based keyboard. - <c>disabled</c>: Terminal has PIN entry capability but PIN pad is not currently operative.</summary>
    [JsonProperty("pin_entry_capability")]
    public string? PinEntryCapability { get; set; }

    /// <summary>Indicate whether the POS terminal could respond to a <c>request_pin</c> action. Default is <c>false</c>.</summary>
    [JsonProperty("support_single_tap_with_pin")]
    public bool? SupportSingleTapWithPin { get; set; }

    /// <summary>List of <c>pan_entry_modes</c> supported by the terminal.</summary>
    [JsonProperty("supported_pan_entry_modes")]
    public List<string>? SupportedPanEntryModes { get; set; }

    /// <summary>An up to 8 digit alphanumeric unique identifier used to identify the terminal at the card acceptor location of the user’s POS system.</summary>
    [JsonProperty("terminal_identifier")]
    public string? TerminalIdentifier { get; set; }

    /// <summary>Type of the POS terminal that processes this payment. - <c>attended_pos</c>: dedicated pos devices that attended by a merchant staff. - <c>unattended_pos</c>: dedicated pos devices that not attended. - <c>android_softpos</c>: android mobile devices that can work as pos device with software. - <c>ios_softpos</c>: iOS mobile devices that can work as pos device with software.</summary>
    [JsonProperty("terminal_type")]
    public string? TerminalType { get; set; }

    /// <summary>Indicate whether the reader is embedded in a mobile POS device. Default is <c>true</c>.</summary>
    [JsonProperty("use_embedded_reader")]
    public bool? UseEmbeddedReader { get; set; }
}
