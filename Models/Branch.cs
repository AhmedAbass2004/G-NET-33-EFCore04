public class Branch
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;

    public Manager Manager { get; set; } = default!;

    public ICollection<Account> Accounts { get; set; } = default!;
}
