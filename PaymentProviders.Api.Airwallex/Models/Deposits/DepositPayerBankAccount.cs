using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The bank account of the payer.</summary>
public class DepositPayerBankAccount
{
    /// <summary>Australia BSB information.</summary>
    [JsonProperty("au_bsb")]
    public BankAccountAUBsb? AuBsb { get; set; }

    /// <summary>Australian NPP PayID information.</summary>
    [JsonProperty("au_payid")]
    public BankAccountAUPayid? AuPayid { get; set; }

    /// <summary>Brazil bank code information.</summary>
    [JsonProperty("br_bank_code")]
    public BankAccountBRBankCode? BrBankCode { get; set; }

    /// <summary>Canada institution number information.</summary>
    [JsonProperty("ca_institution_number")]
    public BankAccountCAInstitutionNumber? CaInstitutionNumber { get; set; }

    /// <summary>China cnaps code information.</summary>
    [JsonProperty("cn_cnaps_code")]
    public BankAccountCNCnapsCode? CnCnapsCode { get; set; }

    /// <summary>Denmark bank code information.</summary>
    [JsonProperty("dk_bank_code")]
    public BankAccountDKBankCode? DkBankCode { get; set; }

    /// <summary>Greate Britain sort code information.</summary>
    [JsonProperty("gb_sort_code")]
    public BankAccountGBSortCode? GbSortCode { get; set; }

    /// <summary>Hong Kong bank code information.</summary>
    [JsonProperty("hk_bank_code")]
    public BankAccountHKBankCode? HkBankCode { get; set; }

    /// <summary>IBAN information.</summary>
    [JsonProperty("iban")]
    public BankAccountIban? Iban { get; set; }

    /// <summary>The institution of the financial account.</summary>
    [JsonProperty("institution")]
    public BankAccountInstitution? Institution { get; set; }

    /// <summary>Japan bank code information.</summary>
    [JsonProperty("jp_bank_code")]
    public BankAccountJPBankCode? JpBankCode { get; set; }

    /// <summary>Korea bank code information.</summary>
    [JsonProperty("kr_bank_code")]
    public BankAccountKRBankCode? KrBankCode { get; set; }

    /// <summary>Mexico bank code information.</summary>
    [JsonProperty("mx_bank_code")]
    public BankAccountMXBankCode? MxBankCode { get; set; }

    /// <summary>Financial account name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>New Zealand bank code information.</summary>
    [JsonProperty("nz_bank_code")]
    public BankAccountNZBankCode? NzBankCode { get; set; }

    /// <summary>Partial bank information.</summary>
    [JsonProperty("partial")]
    public BankAccountPartial? Partial { get; set; }

    /// <summary>Philippines bank code information.</summary>
    [JsonProperty("ph_bank_code")]
    public BankAccountPHBankCode? PhBankCode { get; set; }

    /// <summary>SWIFT information.</summary>
    [JsonProperty("swift_code")]
    public BankAccountSwiftCode? SwiftCode { get; set; }

    /// <summary>The type of the bank account identifier.</summary>
    /// <seealso cref="DepositPayerBankAccountType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>United States ACH information.</summary>
    [JsonProperty("us_ach")]
    public BankAccountUSAch? UsAch { get; set; }

    /// <summary>United States wire information.</summary>
    [JsonProperty("us_wire")]
    public BankAccountUSWire? UsWire { get; set; }
}
