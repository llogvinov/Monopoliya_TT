namespace Monopoliya;

public class ConsoleReportPrinter : IReportPrinter
{
    public void PrintGroupedTransactions(List<TransactionGroupReport> report)
    {
        Console.WriteLine("Группировка транзакций по типу:\n");
        foreach (var group in report)
        {
            Console.WriteLine($"--- {group.Type}. Сумма группы: {group.Total:N2}");
            foreach (var item in group.Transactions)
            {
                Console.WriteLine($"{item.Transaction.Date:yyyy-MM-dd} \t| {item.Wallet.Name} \t| {item.Transaction.Amount:N2} \t| {item.Transaction.Description}");
            }
            Console.WriteLine();
        }
    }

    public void PrintMostExpensiveTransactions(Dictionary<Wallet, List<Transaction>> report)
    {
        Console.WriteLine("\nТоп-3 траты за месяц по каждому кошельку:\n");
        foreach (var kvp in report)
        {
            var wallet = kvp.Key;
            var expenses = kvp.Value;
            Console.WriteLine($"Кошелек: {wallet.Name} (баланс: {wallet.CurrentBalance:N2} {wallet.Currency})");
            if (!expenses.Any())
            {
                Console.WriteLine(" Нет трат в этом месяце.");
            }
            else
            {
                for (int i = 0; i < expenses.Count; i++)
                {
                    var t = expenses[i];
                    Console.WriteLine($"{i + 1}. {t.Date:yyyy-MM-dd} - {t.Amount:N2} {wallet.Currency} - {t.Description}");
                }
            }
            Console.WriteLine();
        }
    }
}