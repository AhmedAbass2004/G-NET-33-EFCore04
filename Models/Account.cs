public class Account
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = default!;
    public string AccountType { get; set; } = default!;
    public DateTime OpeningDate { get; set; }
    public decimal CurrentBalance { get; set; }

    public int BranchId { get; set; }
    public Branch Branch { get; set; } = default!;

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = default!;
    public ICollection<Transaction> Transactions { get; set; } = default!;
}
