using Microsoft.EntityFrameworkCore;
using TransflowerCostomer.Entities;
namespace TransflowerCostomer.Data;

public class CustomerDataContext : DbContext
{
    public DbSet<Customers> CustomersList {get; set;}

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString = "Server=localhost;Port=3306;Database=demo;User ID=root;Password=password;";
            optionsBuilder.UseMySQL(connectionString);
        }
    }
}