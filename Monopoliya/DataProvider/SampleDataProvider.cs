namespace Monopoliya;

public class SampleDataProvider : IDataProvider
{
    public List<Wallet> GetData() =>
        GenerateSampleData();

    private List<Wallet> GenerateSampleData()
    {
        var wallet1 = new Wallet(Guid.NewGuid(), "Наличные", "RUB", 5000m);
        var wallet2 = new Wallet(Guid.NewGuid(), "Карта", "RUB", 20000m);
        var wallet3 = new Wallet(Guid.NewGuid(), "USD Savings", "USD", 150m);

        var date = DateTime.Now;
        var month = date.Month;
        var year = date.Year;

        var transactionsWallet1 = new List<Transaction>
        {
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 1), 2000m, TransactionType.Income, "Зарплата"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 3), 300m, TransactionType.Expense, "Продукты"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 5), 700m, TransactionType.Expense, "Аренда"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 15), 150m, TransactionType.Expense, "Кафе"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 20), 500m, TransactionType.Income, "Фриланс"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 25), 1000000m, TransactionType.Expense, "Нереальная покупка"),
        };

        var transactionsWallet2 = new List<Transaction>
        {
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 2), 50000m, TransactionType.Income, "Премия"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 4), 1200m, TransactionType.Expense, "Ремонт"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 6), 7000m, TransactionType.Expense, "Поездка"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 7), 1500m, TransactionType.Expense, "Электроника"),
            new Transaction(Guid.NewGuid(), new DateTime(year, Math.Max(1, month - 1), 20), 800m, TransactionType.Expense, "Прошлый месяц расход"),
        };

        var transactionsWallet3 = new List<Transaction>
        {
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 3), 100m, TransactionType.Income, "Процент по вкладу"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 10), 30m, TransactionType.Expense, "Подписка"),
            new Transaction(Guid.NewGuid(), new DateTime(year, month, 21), 60m, TransactionType.Expense, "Покупка"),
        };

        TryAddTransactionsToWallet(wallet1, transactionsWallet1);
        TryAddTransactionsToWallet(wallet2, transactionsWallet2);
        TryAddTransactionsToWallet(wallet3, transactionsWallet3);

        return new List<Wallet> { wallet1, wallet2, wallet3 };
    }

    private void TryAddTransactionsToWallet(Wallet wallet1, List<Transaction> transactionsWallet1)
    {
        foreach (var transaction in transactionsWallet1)
        {
            if (!wallet1.TryAddTransaction(transaction))
            {
                Console.WriteLine("Транзакция не была добавлена, т.к. сумма траты больше, чем баланс");
                Console.WriteLine(transaction.ToString());
            }
        }
    }
}