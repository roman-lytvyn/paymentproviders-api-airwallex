using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>PIN data to continue a card-present transaction, required only if type = <c>submit_card_pin_data</c>.</summary>
public class PaymentIntentsConfirmContinueRequestCardPinData
{
    /// <summary>Encrypted personal identification number.</summary>
    [JsonProperty("encrypted_pin")]
    public string? EncryptedPin { get; set; }

    /// <summary>Key serial number while using DUKPT for PIN encryption.</summary>
    [JsonProperty("key_serial_number")]
    public string? KeySerialNumber { get; set; }
}
