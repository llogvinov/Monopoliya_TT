namespace Monopoliya;

public interface IReportPrinter
{
    void PrintGroupedTransactions(List<TransactionGroupReport> report);
    void PrintMostExpensiveTransactions(Dictionary<Wallet, List<Transaction>> report);
}