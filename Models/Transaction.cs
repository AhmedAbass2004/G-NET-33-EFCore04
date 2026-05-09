public class Transaction
{
    public int Id { get; set; }
    public string TransactionNumber { get; set; } = default!;
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = default!;
    public string Note { get; set; } = default!;

    public int AccountId { get; set; }
    public Account Account { get; set; } = default!;
}
