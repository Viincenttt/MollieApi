namespace Mollie.Api.Models.Webhook;

public static class WebhookEventTypes {
    /// <summary>
    /// A payment link has been paid.
    /// </summary>
    public const string PaymentLinkPaid = "payment-link.paid";

    /// <summary>
    /// A sales invoice has been created.
    /// </summary>
    public const string SalesInvoiceCreated = "sales-invoice.created";

    /// <summary>
    /// A sales invoice has been issued.
    /// </summary>
    public const string SalesInvoiceIssued = "sales-invoice.issued";

    /// <summary>
    /// A sales invoice has been canceled.
    /// </summary>
    public const string SalesInvoiceCanceled = "sales-invoice.canceled";

    /// <summary>
    /// A sales invoice has been paid.
    /// </summary>
    public const string SalesInvoicePaid = "sales-invoice.paid";

    /// <summary>
    /// A payment has been authorized.
    /// </summary>
    public const string PaymentAuthorized = "payment.authorized";

    /// <summary>
    /// A payment has been canceled.
    /// </summary>
    public const string PaymentCanceled = "payment.canceled";

    /// <summary>
    /// A payment has expired.
    /// </summary>
    public const string PaymentExpired = "payment.expired";

    /// <summary>
    /// A payment has failed.
    /// </summary>
    public const string PaymentFailed = "payment.failed";

    /// <summary>
    /// A payment has been paid.
    /// </summary>
    public const string PaymentPaid = "payment.paid";

    /// <summary>
    /// A payment is pending.
    /// </summary>
    public const string PaymentPending = "payment.pending";

    /// <summary>
    /// A payout has been canceled.
    /// </summary>
    public const string PayoutCanceled = "payout.canceled";

    /// <summary>
    /// A payout has been completed.
    /// </summary>
    public const string PayoutCompleted = "payout.completed";

    /// <summary>
    /// A payout has failed.
    /// </summary>
    public const string PayoutFailed = "payout.failed";

    /// <summary>
    /// A payout has been initiated.
    /// </summary>
    public const string PayoutInitiated = "payout.initiated";

    /// <summary>
    /// A payout is being processed at the bank.
    /// </summary>
    public const string PayoutProcessingAtBank = "payout.processing-at-bank";

    /// <summary>
    /// A balance transaction has been created.
    /// </summary>
    public const string BalanceTransactionCreated = "balance-transaction.created";

    /// <summary>
    /// An approved draft transfer has been requested for execution.
    /// </summary>
    public const string BusinessAccountDraftTransferRequested = "business-account-draft-transfer.requested";

    /// <summary>
    /// A draft transfer has been executed.
    /// </summary>
    public const string BusinessAccountDraftTransferExecuted = "business-account-draft-transfer.executed";

    /// <summary>
    /// A draft transfer has failed to execute.
    /// </summary>
    public const string BusinessAccountDraftTransferFailed = "business-account-draft-transfer.failed";

    /// <summary>
    /// A business account has been created.
    /// </summary>
    public const string BusinessAccountCreated = "business-account.created";

    /// <summary>
    /// A report has been generated.
    /// </summary>
    public const string ReportCompleted = "report.completed";

    /// <summary>
    /// A report has failed to generate.
    /// </summary>
    public const string ReportFailed = "report.failed";

    /// <summary>
    /// A dispute has been created for a payment.
    /// </summary>
    public const string DisputeCreated = "dispute.created";

    /// <summary>
    /// A dispute has been updated.
    /// </summary>
    public const string DisputeUpdated = "dispute.updated";

    /// <summary>
    /// A dispute has been resolved.
    /// </summary>
    public const string DisputeResolved = "dispute.resolved";

    /// <summary>
    /// An uploaded file has passed validation.
    /// </summary>
    public const string FileAccepted = "file.accepted";

    /// <summary>
    /// An uploaded file has failed validation or security scanning.
    /// </summary>
    public const string FileRejected = "file.rejected";

    /// <summary>
    /// An uploaded file could not be processed.
    /// </summary>
    public const string FileFailed = "file.failed";

    /// <summary>
    /// All event types
    /// </summary>
    public const string All = "*";
}
