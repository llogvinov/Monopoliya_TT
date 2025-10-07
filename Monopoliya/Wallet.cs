namespace Monopoliya;

public class Wallet
{
    public Guid Id { get; }
    public string Name { get; }
    public string Currency { get; }
    public decimal InitialBalance { get; }

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    public Wallet(Guid? id,
        string name,
        string currency,
        decimal initialBalance)
    {
        Id = id ?? Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Currency = currency ?? throw new ArgumentNullException(nameof(currency));
        InitialBalance = initialBalance;
    }

    public decimal CurrentBalance =>
        InitialBalance +
        _transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount) -
        _transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

    public bool TryAddTransaction(Transaction tx)
    {
        if (tx == null)
            throw new ArgumentNullException(nameof(tx));

        if (tx.Type == TransactionType.Expense && tx.Amount > CurrentBalance)
            return false;

        _transactions.Add(tx);
        return true;
    }

    public IEnumerable<Transaction> GetTransactionsForMonth(int year, int month) =>
        _transactions.Where(t => t.Date.Year == year && t.Date.Month == month);

    public override string ToString() =>
        $"{Name} ({Currency}) — Init: {InitialBalance:N2}, Current: {CurrentBalance:N2}";
}