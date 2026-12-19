using Microsoft.EntityFrameworkCore;
using TransflowerCostomer.Entities;
using TransflowerCostomer.Data;
using System.Transactions;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new CustomerDataContext();
        Console.WriteLine("Transflower Customer Management");

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n1. Add Customer");
            Console.WriteLine("2. Display Customer");
            Console.WriteLine("3. Update Customer");
            Console.WriteLine("4. Delete Customer");
            Console.WriteLine("5. Exit");

            Console.Write("\n Enter choise: ");

            string? choise = Console.ReadLine();

            switch (choise)
            {
                case "1":
                    await AddCustomer(context);
                    break;

                case "2":
                    await DisplayCustomer(context);
                    break;

                // case "3":
                //     await (context);
                //     break;

                // case "4":
                //     await (context);
                //     break;

                case "5":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

//add customer
    static async Task AddCustomer(CustomerDataContext context)
    {        
        Console.Write("Enter CustomerID:");
        int? customerNumber = int.Parse(Console.ReadLine());

        Console.Write("Enter Customer Name:");
        string? fullName = Console.ReadLine();

        Console.Write("Enter Phone:");
        string? mobilePhone = Console.ReadLine();

        Console.Write("Enter AddressLine1:");
        string? address = Console.ReadLine();

        Console.Write("Enter City:");
        string? city = Console.ReadLine();

        Console.Write("Enter State:");
        string? state = Console.ReadLine();

        Console.Write("Enter PostalCode:");
        string? postalCode = Console.ReadLine();

        Console.Write("Enter CreditLimit:");
        decimal? creditLimit = int.Parse(Console.ReadLine());

        Customers customers = new Customers
        {
            CustomerNumber = customerNumber,
            CustomerName = fullName,
            Phone = mobilePhone,
            AddressLine1 = address,
            City = city,
            State = state,
            PostalCode = postalCode,
            CreditLimit = creditLimit
        };

        context.CustomersList.Add(customers);

        await context.SaveChangesAsync();

        Console.WriteLine( $"Customer Added Successfully. ID: {customers.CustomerNumber}");
    }

// select customer
static async Task DisplayCustomer(CustomerDataContext context)
    {
        var customer = await context.CustomersList.AsNoTracking().ToListAsync();
        Console.WriteLine("\n Employee Records");

        foreach(var cust in customer)
        {
            Console.WriteLine($"{cust.CustomerNumber} | {cust.CustomerName} | {cust.Phone} | {cust.AddressLine1} | {cust.City} | {cust.State} | {cust.PostalCode} | {cust.CreditLimit}");
        }
    }

//update customer
static async Task UpdateCustomer(CustomerDataContext context)
    {
        
    }

}