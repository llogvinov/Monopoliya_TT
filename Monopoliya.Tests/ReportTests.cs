namespace Monopoliya.Tests;

public class ReportTests
{
    private Wallet CreateWalletWithTransactions(string name, decimal initialBalance, List<Transaction> transactions)
    {
        var wallet = new Wallet(null, name, "RUB", initialBalance);
        foreach (var t in transactions)
        {
            wallet.TryAddTransaction(t);
        }
        return wallet;
    }

    [Fact]
    public void GetTransactionsGroupedByType_CorrectGroupingAndTotals()
    {
        var date = new DateTime(2025, 10, 10);
        var wallet = CreateWalletWithTransactions("Кошелек1", 1000m, new List<Transaction>
        {
            new Transaction(null, date, 100m, TransactionType.Income, "Зарплата"),
            new Transaction(null, date.AddDays(1), 50m, TransactionType.Expense, "Продукты"),
            new Transaction(null, date.AddDays(2), 150m, TransactionType.Income, "Фриланс"),
        });
        var wallets = new List<Wallet> { wallet };

        var report = ReportGenerator.GetTransactionsGroupedByType(wallets, date.Year, date.Month);

        Assert.Equal(2, report.Count);

        var incomeGroup = report.First(g => g.Type == TransactionType.Income);
        Assert.Equal(250m, incomeGroup.Total);
        Assert.Equal(2, incomeGroup.Transactions.Count);

        var expenseGroup = report.First(g => g.Type == TransactionType.Expense);
        Assert.Equal(50m, expenseGroup.Total);
        Assert.Single(expenseGroup.Transactions);

        Assert.True(incomeGroup.Transactions[0].Transaction.Date < incomeGroup.Transactions[1].Transaction.Date);
    }

    [Fact]
    public void GetMostExpensiveTransactions_ReturnsTopN()
    {
        var date = new DateTime(2025, 10, 10);
        var wallet = CreateWalletWithTransactions("Кошелек1", 1000m, new List<Transaction>
        {
            new Transaction(null, date, 100m, TransactionType.Expense, "Продукты"),
            new Transaction(null, date.AddDays(1), 300m, TransactionType.Expense, "Электроника"),
            new Transaction(null, date.AddDays(2), 200m, TransactionType.Expense, "Транспорт"),
            new Transaction(null, date.AddDays(3), 150m, TransactionType.Income, "Зарплата"),
        });
        var wallets = new List<Wallet> { wallet };

        var top2 = ReportGenerator.GetMostExpensiveTransactions(wallets, date.Year, date.Month, 2);

        Assert.Single(top2);
        var expenses = top2[wallet];
        Assert.Equal(2, expenses.Count);
        Assert.Equal(300m, expenses[0].Amount);
        Assert.Equal(200m, expenses[1].Amount);
    }

    [Fact]
    public void GetTransactionsGroupedByType_EmptyWallets_ReturnsEmpty()
    {
        var wallets = new List<Wallet>();

        var report = ReportGenerator.GetTransactionsGroupedByType(wallets, 2025, 10);

        Assert.Empty(report);
    }

    [Fact]
    public void GetMostExpensiveTransactions_NoExpenses_ReturnsEmptyList()
    {
        var wallet = CreateWalletWithTransactions("Кошелек1", 1000m, new List<Transaction>
        {
            new Transaction(null, new DateTime(2025, 10, 10), 100m, TransactionType.Income, "Salary")
        });
        var wallets = new List<Wallet> { wallet };

        var report = ReportGenerator.GetMostExpensiveTransactions(wallets, 2025, 10, 3);

        Assert.Empty(report[wallet]);
    }
}