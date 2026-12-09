using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Declarant info as business.</summary>
public class AccountCapabilitiesEnableRequestBusinessDeclarantInfo
{
    /// <summary>Declarant's bank account details for verifying the Declarant's identity.</summary>
    [JsonProperty("bank_details")]
    public AccountCapabilitiesEnableRequestBusinessDeclarantInfoBankDetails? BankDetails { get; set; }

    /// <summary>Declarant business email.</summary>
    [JsonProperty("contact_email")]
    public string? ContactEmail { get; set; }

    /// <summary>Economic category code for the Declarant business, one of <c>100</c>,<c>110</c>,<c>120</c>,<c>130</c>,<c>140</c>,<c>141</c>,<c>142</c>,<c>143</c>,<c>149</c>,<c>150</c>,<c>151</c>,<c>159</c>,<c>160</c>,<c>170</c>,<c>171</c>,<c>172</c>,<c>173</c>,<c>174</c>,<c>175</c>,<c>179</c>,<c>190</c>,<c>200</c>,<c>210</c>,<c>220</c>,<c>230</c>,<c>240</c>,<c>290</c>,<c>300</c>,<c>310</c>,<c>320</c>,<c>330</c>,<c>340</c>,<c>390</c>,<c>400</c>,<c>900</c>.</summary>
    [JsonProperty("economic_category_code")]
    public string? EconomicCategoryCode { get; set; }

    /// <summary>Whether the business is registered in a special economic zone.</summary>
    [JsonProperty("is_special_economic_zone")]
    public bool? IsSpecialEconomicZone { get; set; }

    /// <summary>Code to identify the specific special economic zone, one of <c>00</c>,<c>01</c>,<c>02</c>,<c>03</c>,<c>04</c>,<c>05</c>,<c>06</c>,<c>07</c>,<c>08</c>,<c>09</c>,<c>10</c>,<c>11</c>,<c>12</c>,<c>60</c>,<c>99</c>.</summary>
    [JsonProperty("special_economic_zone_business_type")]
    public string? SpecialEconomicZoneBusinessType { get; set; }
}
