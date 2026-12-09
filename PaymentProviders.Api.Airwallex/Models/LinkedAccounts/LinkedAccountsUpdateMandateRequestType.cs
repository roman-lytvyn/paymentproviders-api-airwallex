namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of the source of your funds.</summary>
public static class LinkedAccountsUpdateMandateRequestType
{
    public const string AuBecsDebit = "AU_BECS_DEBIT";

    public const string UsAchDebit = "US_ACH_DEBIT";

    public const string UsFedwireDebit = "US_FEDWIRE_DEBIT";

    public const string GbBacsDebit = "GB_BACS_DEBIT";

    public const string EuSepaDebit = "EU_SEPA_DEBIT";

    public const string CaEftDebit = "CA_EFT_DEBIT";

    public const string HkFpsDebit = "HK_FPS_DEBIT";

    public const string SgEgiroDebit = "SG_EGIRO_DEBIT";

    public const string AuPaytoDebit = "AU_PAYTO_DEBIT";

    public const string NzBecsDebit = "NZ_BECS_DEBIT";
}
