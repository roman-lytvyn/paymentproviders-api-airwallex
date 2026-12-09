using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GetScaleReportRes
{
    /// <summary>URL that can be used to retrieve the file. For security reasons, this URL expires 1 minute after it is generated. Only returned if the report status is <c>COMPLETED</c>.</summary>
    [JsonProperty("download_url")]
    public string? DownloadUrl { get; set; }

    /// <summary>Download URL expiry timestamp in ISO8601 standard (UTC). Only returned if the status is <c>COMPLETED</c>.</summary>
    [JsonProperty("download_url_expires_at")]
    public string? DownloadUrlExpiresAt { get; set; }

    /// <summary>Reason for the report generation failing. Only returned if the status is <c>FAILED</c>.</summary>
    /// <seealso cref="GetScaleReportResFailedReason"/>
    [JsonProperty("failed_reason")]
    public string? FailedReason { get; set; }

    /// <summary>File format of the report. Currently supported formats: <c>CSV</c>.</summary>
    [JsonProperty("file_format")]
    public string? FileFormat { get; set; }

    /// <summary>File name of the report.</summary>
    [JsonProperty("file_name")]
    public string? FileName { get; set; }

    /// <summary>Timestamp (inclusive, in ISO8601 standard, UTC) to specify data records that the report should include. This parameter is a filter for: * <c>created_at</c> field in the <c>TRANSACTION_RECON_REPORT</c> * <c>created_at</c> field in the <c>PAYOUT_REPORT</c> * <c>created_at</c> field in the <c>ISSUING_TRANSACTION_REPORT</c> * <c>created_at</c> field in the <c>APPLICATION_FEE_REPORT</c> * <c>created_at</c> field in the <c>PLATFORM_LIQUIDITY_TRANSACTION_REPORT</c> * <c>date</c> field in the <c>PLATFORM_LIQUIDITY_EOD_BALANCE_REPORT</c> For example, request a Platform report with <c>from_created_at</c> = <c>2023-01-01</c> and <c>to_created_at</c> = <c>2023-01-02</c> to obtain records created during the day <c>2023-01-01</c> in UTC. The max interval size between <c>from_created_at</c> and <c>to_created_at</c> is 366 days.</summary>
    [JsonProperty("from_created_at")]
    public string? FromCreatedAt { get; set; }

    /// <summary>Timestamp (inclusive, in ISO8601 standard, UTC) to specify data records that the report should include. This parameter is a filter for: * <c>last_update</c> field in the <c>TRANSACTION_RECON_REPORT</c> * <c>last_update</c> field in the <c>PAYOUT_REPORT</c> * <c>last_update</c> field in the <c>ISSUING_TRANSACTION_REPORT</c> * <c>last_update</c> field in the <c>APPLICATION_FEE_REPORT</c> * <c>updated_at</c> field in the <c>PLATFORM_LIQUIDITY_TRANSACTION_REPORT</c> * <c>date</c> field in the <c>PLATFORM_LIQUIDITY_EOD_BALANCE_REPORT</c> For example, request a Platform report with <c>from_updated_at</c> = <c>2023-01-01</c> and <c>to_updated_at</c> = <c>2023-01-02</c> to obtain records last updated during the day <c>2023-01-01</c> in UTC. The max interval size between <c>from_updated_at</c> and <c>to_updated_at</c> is 366 days.</summary>
    [JsonProperty("from_updated_at")]
    public string? FromUpdatedAt { get; set; }

    /// <summary>Airwallex-generated unique identifier for the report.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Status of the report availability for download.</summary>
    /// <seealso cref="GetScaleReportResStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Timestamp (exclusive, in ISO8601 standard, UTC) to specify data records that the report should include. This parameter is a filter for: * <c>created_at</c> field in the <c>TRANSACTION_RECON_REPORT</c> * <c>created_at</c> field in the <c>PAYOUT_REPORT</c> * <c>created_at</c> field in the <c>ISSUING_TRANSACTION_REPORT</c> * <c>created_at</c> field in the <c>APPLICATION_FEE_REPORT</c> * <c>created_at</c> field in the <c>PLATFORM_LIQUIDITY_TRANSACTION_REPORT</c> * <c>date</c> field in the <c>PLATFORM_LIQUIDITY_EOD_BALANCE_REPORT</c> For example, request a Platform report with <c>from_created_at</c> = <c>2023-01-01</c> and <c>to_created_at</c> = <c>2023-01-02</c> to obtain records created during the day <c>2023-01-01</c> in UTC. The max interval size between <c>from_created_at</c> and <c>to_created_at</c> is 366 days.</summary>
    [JsonProperty("to_created_at")]
    public string? ToCreatedAt { get; set; }

    /// <summary>Timestamp (exclusive, in ISO8601 standard, UTC) to specify data records that the report should include. This parameter is a filter for: * <c>last_update</c> field in the <c>TRANSACTION_RECON_REPORT</c> * <c>last_update</c> field in the <c>PAYOUT_REPORT</c> * <c>last_update</c> field in the <c>ISSUING_TRANSACTION_REPORT</c> * <c>last_update</c> field in the <c>APPLICATION_FEE_REPORT</c> * <c>updated_at</c> field in the <c>PLATFORM_LIQUIDITY_TRANSACTION_REPORT</c> * <c>date</c> field in the <c>PLATFORM_LIQUIDITY_EOD_BALANCE_REPORT</c> For example, request a Platform report with <c>from_updated_at</c> = <c>2023-01-01</c> and <c>to_updated_at</c> = <c>2023-01-02</c> to obtain records last updated during the day <c>2023-01-01</c> in UTC. The max interval size between <c>from_updated_at</c> and <c>to_updated_at</c> is 366 days.</summary>
    [JsonProperty("to_updated_at")]
    public string? ToUpdatedAt { get; set; }

    /// <summary>Type of report requested. Currently supported report types: * <c>TRANSACTION_RECON_REPORT</c>: All financial transactions having occurred on your Platform account and connected accounts. * <c>PAYOUT_REPORT</c>: Details of all payouts out of your Platform account and connected accounts, across all payout statuses. * <c>BALANCE_REPORT</c>: Balances of your Platform account and connected accounts. * <c>ACCOUNT_REPORT</c>: Account-related information for your Platform and connected accounts, including KYC &amp; KYB information. * <c>ISSUING_TRANSACTION_REPORT</c>: All issuing transactions having occurred on your Platform account and connected accounts. * <c>APPLICATION_FEE_REPORT</c>: A consolidated list of application fees that a Platform account charges its connected accounts. * <c>PLATFORM_LIQUIDITY_TRANSACTION_REPORT</c>: Transactions across all Platform Liquidity Program accounts under your Platform account, including both program accounts and program subscriber accounts. * <c>PLATFORM_LIQUIDITY_EOD_BALANCE_REPORT</c>: End-of-day balances across all Platform Liquidity Program accounts under your Platform account, with one record per program, currency, and UTC calendar day.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
