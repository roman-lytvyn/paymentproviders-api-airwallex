using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItem
{
    /// <summary>Rental agreement number.</summary>
    [JsonProperty("agreement_number")]
    public string? AgreementNumber { get; set; }

    /// <summary>Driver email address for communication and confirmations.</summary>
    [JsonProperty("driver_email")]
    public string? DriverEmail { get; set; }

    /// <summary>Full legal name of the driver.</summary>
    [JsonProperty("driver_name")]
    public string? DriverName { get; set; }

    /// <summary>Nationality of the driver (ISO 3166-1 alpha-2 code).</summary>
    [JsonProperty("driver_nationality")]
    public string? DriverNationality { get; set; }

    /// <summary>Driver phone number.</summary>
    [JsonProperty("driver_phone")]
    public string? DriverPhone { get; set; }

    /// <summary>The return address of this rental.</summary>
    [JsonProperty("drop_off_address")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItemDropOffAddress? DropOffAddress { get; set; }

    /// <summary>Rental drop-off time, in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("drop_off_at")]
    public string? DropOffAt { get; set; }

    /// <summary>The list of insurances.</summary>
    [JsonProperty("insurances")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItemInsurancesItem>? Insurances { get; set; }

    /// <summary>The start address of this rental.</summary>
    [JsonProperty("pick_up_address")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItemPickUpAddress? PickUpAddress { get; set; }

    /// <summary>Rental pick-up time, in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("pick_up_at")]
    public string? PickUpAt { get; set; }

    /// <summary>Rental amount excluding tax.</summary>
    [JsonProperty("pre_tax_amount")]
    public decimal? PreTaxAmount { get; set; }

    /// <summary>Taxes and fees applied to the rental price.</summary>
    [JsonProperty("tax_amount")]
    public decimal? TaxAmount { get; set; }

    /// <summary>The details of the vehicle.</summary>
    [JsonProperty("vehicle")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItemVehicle? Vehicle { get; set; }
}
