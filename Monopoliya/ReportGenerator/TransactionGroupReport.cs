namespace Monopoliya;

public record TransactionGroupReport(TransactionType Type, decimal Total, List<TransactionReportItem> Transactions);