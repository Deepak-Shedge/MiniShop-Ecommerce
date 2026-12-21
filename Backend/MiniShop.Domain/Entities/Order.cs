using System.Dynamic;

namespace MiniShop.Domain.Entities;

public class Order
{
    public int Id {get;set;}

    public DateTime OrderDate {get;set;}

    public Decimal TotalAmount {get;set;}

    public string Status {get;set;}="Pending";

    public Product Product{get;set;}=null!;
}