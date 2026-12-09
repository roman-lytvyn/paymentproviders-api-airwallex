using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ReferenceDataUploadOrderItemsRequestItem
{
    /// <summary>Category of your sales order. One of <c>goods_trade_online</c>, <c>goods_trade_offline</c>, <c>services_trade_education_and_training</c>, <c>services_trade_international_logistics</c>, <c>services_trade_software</c>, <c>services_trade_professional</c>, <c>services_trade_travel</c>, <c>services_trade_travel_and_hospitality</c>.</summary>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>Order currency in ISO format, One of <c>AED</c>,<c>ALL</c>,<c>AMD</c>,<c>ANG</c>,<c>AOA</c>,<c>ARS</c>,<c>AUD</c>,<c>AWG</c>,<c>AZN</c>,<c>BAM</c>,<c>BBD</c>,<c>BDT</c>,<c>BGN</c>,<c>BIF</c>,<c>BMD</c>,<c>BND</c>,<c>BOB</c>,<c>BRL</c>,<c>BSD</c>,<c>BTN</c>,<c>BWP</c>,<c>BZD</c>,<c>CAD</c>,<c>CHF</c>,<c>CLP</c>,<c>COP</c>,<c>CRC</c>,<c>CVE</c>,<c>CZK</c>,<c>DJF</c>,<c>DKK</c>,<c>DOP</c>,<c>DZD</c>,<c>EGP</c>,<c>ERN</c>,<c>ETB</c>,<c>EUR</c>,<c>FJD</c>,<c>FKP</c>,<c>GBP</c>,<c>GEL</c>,<c>GHS</c>,<c>GIP</c>,<c>GMD</c>,<c>GNF</c>,<c>GTQ</c>,<c>GYD</c>,<c>HKD</c>,<c>HNL</c>,<c>HRK</c>,<c>HUF</c>,<c>IDR</c>,<c>ILS</c>,<c>INR</c>,<c>ISK</c>,<c>JMD</c>,<c>JOD</c>,<c>JPY</c>,<c>KES</c>,<c>KGS</c>,<c>KHR</c>,<c>KMF</c>,<c>KRW</c>,<c>KWD</c>,<c>KYD</c>,<c>KZT</c>,<c>LAK</c>,<c>LBP</c>,<c>LKR</c>,<c>LRD</c>,<c>LSL</c>,<c>LYD</c>,<c>MAD</c>,<c>MDL</c>,<c>MGA</c>,<c>MKD</c>,<c>MNT</c>,<c>MOP</c>,<c>MRU</c>,<c>MUR</c>,<c>MVR</c>,<c>MWK</c>,<c>MXN</c>,<c>MYR</c>,<c>NAD</c>,<c>NIO</c>,<c>NOK</c>,<c>NPR</c>,<c>NZD</c>,<c>OMR</c>,<c>PAB</c>,<c>PEN</c>,<c>PGK</c>,<c>PHP</c>,<c>PKR</c>,<c>PLN</c>,<c>PYG</c>,<c>QAR</c>,<c>RON</c>,<c>RSD</c>,<c>RWF</c>,<c>SAR</c>,<c>SBD</c>,<c>SCR</c>,<c>SEK</c>,<c>SGD</c>,<c>SHP</c>,<c>SLL</c>,<c>SRD</c>,<c>STN</c>,<c>SVC</c>,<c>SZL</c>,<c>THB</c>,<c>TJS</c>,<c>TMT</c>,<c>TND</c>,<c>TOP</c>,<c>TRY</c>,<c>TTD</c>,<c>TWD</c>,<c>TZS</c>,<c>UAH</c>,<c>UGX</c>,<c>USD</c>,<c>UYU</c>,<c>UZS</c>,<c>VND</c>,<c>VUV</c>,<c>WST</c>,<c>XAF</c>,<c>XCD</c>,<c>XOF</c>,<c>XPF</c>,<c>ZAR</c>,<c>ZMW</c>.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Description of the order.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Item name (min. 2 character and max. 256 characters).</summary>
    [JsonProperty("item_name")]
    public string? ItemName { get; set; }

    /// <summary>Quantity of the item, must be an integer.</summary>
    [JsonProperty("item_quantity")]
    public decimal? ItemQuantity { get; set; }

    /// <summary>Short reference for reconciliation purposes, which will not be passed to external parties.</summary>
    [JsonProperty("item_reference")]
    public string? ItemReference { get; set; }

    /// <summary>Item's unit price.</summary>
    [JsonProperty("item_unit_price")]
    public decimal? ItemUnitPrice { get; set; }

    /// <summary>URL of the item (min. 1 characters and max. 1000 characters).</summary>
    [JsonProperty("item_url")]
    public string? ItemUrl { get; set; }

    /// <summary>Line total of the item.</summary>
    [JsonProperty("line_total")]
    public decimal? LineTotal { get; set; }

    /// <summary>Order date time in ISO format, (formatted in ISO08601 datetime format), no more than 350 days old.</summary>
    [JsonProperty("order_datetime")]
    public string? OrderDatetime { get; set; }

    /// <summary>Order unique identifier (min. 1 characters and max. 50 characters).</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Name of the logistics provider.</summary>
    [JsonProperty("shipment_provider")]
    public string? ShipmentProvider { get; set; }

    /// <summary>Tracking number issued by the logistics provider (min. 5 characters and max. 35 characters).</summary>
    [JsonProperty("shipment_tracking_number")]
    public string? ShipmentTrackingNumber { get; set; }
}
