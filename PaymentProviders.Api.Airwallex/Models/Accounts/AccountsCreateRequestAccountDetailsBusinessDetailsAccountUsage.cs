using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The intended purpose of the account, such as product usage and monthly turnover.</summary>
public class AccountsCreateRequestAccountDetailsBusinessDetailsAccountUsage
{
    /// <summary>The approximate amount of revenue a business generates in a month.</summary>
    [JsonProperty("estimated_monthly_revenue")]
    public AccountsCreateRequestAccountDetailsBusinessDetailsAccountUsageEstimatedMonthlyRevenue? EstimatedMonthlyRevenue { get; set; }

    /// <summary>Intended product usage. <c>ACCEPT_ONLINE_PAYMENTS</c>,<c>COLLECT_MARKETPLACE_PROCEEDS</c>, <c>RECEIVE_TRANSFERS</c>,<c>GET_PAID</c>,<c>CONVERT_FUNDS</c>, <c>MAKE_TRANSFERS</c>,<c>CREATE_CARDS</c>,<c>MANAGE_EXPENSES</c>, <c>USE_AWX_API</c>,<c>TRANSFER_CNY_INBOUND</c>.</summary>
    [JsonProperty("product_reference")]
    public List<string>? ProductReference { get; set; }
}
