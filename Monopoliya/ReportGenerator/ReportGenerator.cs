namespace Monopoliya;

public static class ReportGenerator
{
    public static List<TransactionGroupReport> GetTransactionsGroupedByType(List<Wallet> wallets, int year, int month)
    {
        var allTransactions = wallets
            .SelectMany(w => w.GetTransactionsForMonth(year, month)
            .Select(t => new TransactionReportItem(w, t)))
            .ToList();

        return allTransactions
            .GroupBy(x => x.Transaction.Type)
            .Select(g => new TransactionGroupReport(
                g.Key,
                g.Sum(x => x.Transaction.Amount),
                g.OrderBy(x => x.Transaction.Date).ToList()))
            .OrderByDescending(g => g.Total)
            .ToList();
    }

    public static Dictionary<Wallet, List<Transaction>> GetMostExpensiveTransactions(List<Wallet> wallets, int year, int month, int count)
    {
        return wallets.ToDictionary(
            w => w,
            w => w.GetTransactionsForMonth(year, month)
                .Where(t => t.Type == TransactionType.Expense)
                .OrderByDescending(t => t.Amount)
                .Take(count)
                .ToList());
    }
}