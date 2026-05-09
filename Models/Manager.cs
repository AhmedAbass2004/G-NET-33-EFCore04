public class Manager
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public DateTime HireDate { get; set; }
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = default!;
}
