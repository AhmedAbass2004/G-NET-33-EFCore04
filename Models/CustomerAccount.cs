public class CustomerAccount
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;

    public int AccountId { get; set; }
    public Account Account { get; set; } = default!;

    public DateTime OwnershipStartDate { get; set; }
    public string OwnershipType { get; set; } = default!;
    public string AccountStatus { get; set; } = default!;
}
