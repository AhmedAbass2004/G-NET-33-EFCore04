public class MenuService
{
    private readonly BankContext _context;

    public MenuService(BankContext context)
    {
        _context = context;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("\tNational Bank - Management");
            Console.WriteLine("==================================");
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account");
            Console.WriteLine("3) Update Account Status (Active / Closed)");
            Console.WriteLine("4) Remove an Account From a Customer");
            Console.WriteLine("5) List all Customers (With Accounts)");
            Console.WriteLine("0) Exit");
            Console.WriteLine("----------------------------------");
            Console.Write("Enter Choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCustomer();
                    break;

                case "2":
                    OpenAccount();
                    break;

                case "3":
                    UpdateAccount();
                    break;

                case "4":
                    RemoveAccount();
                    break;

                case "5":
                    ListCustomers();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    void AddCustomer()
    {
        Console.WriteLine("\n--- Add a new Customer ---");

        string? fullName = null,
            nationalId = null,
            dateOfBirth = null,
            email = null,
            phoneNumber = null,
            address = null,
            customerType = null;

        while (string.IsNullOrWhiteSpace(fullName))
        {
            Console.Write("Full Name: ");
            fullName = Console.ReadLine();
        }

        while (string.IsNullOrWhiteSpace(nationalId))
        {
            Console.Write("National ID: ");
            nationalId = Console.ReadLine();
        }

        while (string.IsNullOrWhiteSpace(dateOfBirth))
        {
            Console.Write("Date of Birth (yyyy-MM-dd): ");
            dateOfBirth = Console.ReadLine();

            if (!DateTime.TryParse(dateOfBirth, out _))
            {
                Console.WriteLine("Invalid date format.");
                dateOfBirth = null;
            }
        }

        while (string.IsNullOrWhiteSpace(email))
        {
            Console.Write("Email: ");
            email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                Console.WriteLine("Invalid email.");
                email = null;
            }
        }

        while (string.IsNullOrWhiteSpace(phoneNumber))
        {
            Console.Write("Phone Number: ");
            phoneNumber = Console.ReadLine();
        }

        while (string.IsNullOrWhiteSpace(address))
        {
            Console.Write("Address: ");
            address = Console.ReadLine();
        }

        while (string.IsNullOrWhiteSpace(customerType))
        {
            Console.WriteLine("Customer Type:");
            Console.WriteLine("1) Individual");
            Console.WriteLine("2) Corporate");
            Console.Write("Choose: ");

            customerType = Console.ReadLine();

            if (customerType != "1" && customerType != "2")
            {
                Console.WriteLine("Invalid choice.");
                customerType = null;
            }
        }

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = DateTime.Parse(dateOfBirth),
            Email = email,
            PhoneNumber = phoneNumber,
            Address = address,
            CustomerType = customerType == "1" ? "Individual" : "Corporate",
        };

        _context.Customers.Add(customer);
        _context.SaveChanges();

        Console.WriteLine("Customer added successfully.");
    }

    void OpenAccount()
    {
        Console.WriteLine("\n--- Open a new Account ---");

        int customerId;
        int branchId;
        decimal balance;
        string? accountType = null;

        Console.Write("Customer ID: ");
        while (!int.TryParse(Console.ReadLine(), out customerId))
        {
            Console.Write("Invalid ID. Enter Customer ID: ");
        }

        var customer = _context.Customers.Find(customerId);

        if (customer == null)
        {
            Console.WriteLine("Customer not found.");
            return;
        }

        while (string.IsNullOrWhiteSpace(accountType))
        {
            Console.WriteLine("Account Type:");
            Console.WriteLine("1) Savings");
            Console.WriteLine("2) Current");
            Console.Write("Choose: ");

            var choice = Console.ReadLine();

            if (choice == "1")
                accountType = "Savings";
            else if (choice == "2")
                accountType = "Current";
            else
                Console.WriteLine("Invalid choice.");
        }

        Console.Write("Initial Balance: ");
        while (!decimal.TryParse(Console.ReadLine(), out balance))
        {
            Console.Write("Invalid balance. Enter again: ");
        }

        Console.Write("Branch ID: ");
        while (!int.TryParse(Console.ReadLine(), out branchId))
        {
            Console.Write("Invalid Branch ID. Enter again: ");
        }

        var account = new Account
        {
            AccountNumber = Guid.NewGuid().ToString(),
            AccountType = accountType,
            OpeningDate = DateTime.Now,
            CurrentBalance = balance,
            BranchId = branchId,
        };

        _context.Accounts.Add(account);
        _context.SaveChanges();

        var customerAccount = new CustomerAccount
        {
            CustomerId = customerId,
            AccountId = account.Id,
            AccountStatus = "Active",
        };

        Console.WriteLine($"Validating branch {branchId} and Customer #{customerId}...");

        _context.CustomerAccounts.Add(customerAccount);
        _context.SaveChanges();

        Console.WriteLine("Account opened successfully.");
    }

    void UpdateAccount()
    {
        Console.WriteLine("\n--- Update Account Status ---");

        Console.Write("Enter Customer Account ID: ");

        int customerAccountId;

        while (!int.TryParse(Console.ReadLine(), out customerAccountId))
        {
            Console.Write("Invalid ID. Enter again: ");
        }

        var acc = _context.CustomerAccounts.Find(customerAccountId);

        if (acc == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        Console.WriteLine($"Current Status: {acc.AccountStatus}");
        Console.WriteLine("1) Active");
        Console.WriteLine("2) Closed");
        Console.Write("Choose new status: ");

        var choice = Console.ReadLine();

        if (choice == "1")
            acc.AccountStatus = "Active";
        else if (choice == "2")
            acc.AccountStatus = "Closed";
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        _context.SaveChanges();

        Console.WriteLine("Account status updated successfully.");
    }

    void RemoveAccount()
    {
        Console.WriteLine("\n--- Remove Account ---");

        Console.Write("Enter Customer Account ID: ");

        int customerAccountId;

        while (!int.TryParse(Console.ReadLine(), out customerAccountId))
        {
            Console.Write("Invalid ID. Enter again: ");
        }

        var acc = _context.CustomerAccounts.Find(customerAccountId);

        if (acc == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        _context.CustomerAccounts.Remove(acc);
        _context.SaveChanges();

        Console.WriteLine("Account removed successfully.");
    }

    void ListCustomers()
    {
        Console.WriteLine("\n--- Customers List ---");

        var customers = _context
            .Customers.Select(c => new
            {
                c.Id,
                c.FullName,
                Accounts = c.CustomerAccounts.Select(a => new
                {
                    a.Account.AccountNumber,
                    a.Account.AccountType,
                    a.AccountStatus,
                }),
            })
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"\nCustomer ID: {customer.Id}");
            Console.WriteLine($"Name: {customer.FullName}");

            foreach (var acc in customer.Accounts)
            {
                Console.WriteLine($" - Account Number: {acc.AccountNumber}");
                Console.WriteLine($"   Type: {acc.AccountType}");
                Console.WriteLine($"   Status: {acc.AccountStatus}");
            }
        }
    }
}
