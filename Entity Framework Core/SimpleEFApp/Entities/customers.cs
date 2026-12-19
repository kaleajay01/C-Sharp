using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransflowerCostomer.Entities;

[Table("customers")]
public class Customers
{
    [Key]
    [Column("customerNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int? CustomerNumber{ get; set;}

    [Column("customerName", TypeName ="varchar(50)")]
    public string? CustomerName {get; set;}

    [Column("phone", TypeName ="varchar(50)")]
    public string? Phone {get; set;}

    [Column("addressLine1", TypeName ="varchar(50)")]
    public string? AddressLine1 {get; set;}

    [Column("city", TypeName ="varchar(50)")]
    public string? City {get; set;}

    [Column("state", TypeName ="varchar(50)")]
    public string? State {get; set;}

    [Column("postalCode", TypeName ="varchar(15)")]
    public string? PostalCode {get; set;}

    [Column("creditLimit", TypeName ="decimal(10,2)")]
    public decimal? CreditLimit {get; set;}

}   