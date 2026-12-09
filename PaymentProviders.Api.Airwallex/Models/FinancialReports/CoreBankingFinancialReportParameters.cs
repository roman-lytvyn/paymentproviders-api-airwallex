using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Parameters used to generate report.</summary>
public class CoreBankingFinancialReportParameters
{
    /// <summary>Currencies included in the report.</summary>
    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }

    /// <summary>Start date of the report (inclusive).</summary>
    [JsonProperty("from_date")]
    public string? FromDate { get; set; }

    /// <summary>Timezone of the user.</summary>
    [JsonProperty("time_zone")]
    public string? TimeZone { get; set; }

    /// <summary>End date of the report (inclusive).</summary>
    [JsonProperty("to_date")]
    public string? ToDate { get; set; }

    /// <summary>Transaction types included in the report.</summary>
    [JsonProperty("transaction_types")]
    public List<string>? TransactionTypes { get; set; }
}
