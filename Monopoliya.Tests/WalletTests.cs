namespace Monopoliya.Tests;

public class WalletTests
{
    [Fact]
    public void CurrentBalance_ComputesCorrectly()
    {
        var wallet = new Wallet(null, "Test", "RUB", 1000m);
        wallet.TryAddTransaction(new Transaction(null, DateTime.Now, 500m, TransactionType.Income, "Income"));
        wallet.TryAddTransaction(new Transaction(null, DateTime.Now, 200m, TransactionType.Expense, "Expense"));

        Assert.Equal(1300m, wallet.CurrentBalance);
    }

    [Fact]
    public void TryAddTransaction_PreventsExpenseExceedingBalance()
    {
        var wallet = new Wallet(null, "Test2", "RUB", 100m);
        var transaction = new Transaction(null, DateTime.Now, 200m, TransactionType.Expense, "Большая покупка");

        var result = wallet.TryAddTransaction(transaction);

        Assert.False(result);
        Assert.Empty(wallet.Transactions);
    }

    [Fact]
    public void GetTransactionsForMonth_FiltersCorrectMonth()
    {
        var wallet = new Wallet(null, "Test3", "RUB", 100m);
        var date = DateTime.Now;
        wallet.TryAddTransaction(new Transaction(null, date, 10m, TransactionType.Expense));
        wallet.TryAddTransaction(new Transaction(null, date.AddMonths(-1), 20m, TransactionType.Expense));

        var list = wallet.GetTransactionsForMonth(date.Year, date.Month).ToList();
        Assert.Single(list);
        Assert.Equal(10m, list[0].Amount);
    }
}