namespace Monopoliya;

public class Transaction
{
    public Guid Id { get; }
    public DateTime Date { get; }
    public decimal Amount { get; }
    public TransactionType Type { get; }
    public string Description { get; }

    public Transaction(Guid? id,
        DateTime date,
        decimal amount,
        TransactionType type,
        string description = "")
    {
        Id = id ?? Guid.NewGuid();
        Date = date;
        Amount = amount;
        Type = type;
        Description = description ?? string.Empty;
    }

    public override string ToString() =>
        $"{Date:yyyy-MM-dd} | {Type} | {Amount:N2} | {Description}";
}