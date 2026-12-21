namespace MiniShop.Domain.Entities;

public class Product
{
    public int Id {get;set;}

    public string Name {get;set;}=string.Empty;

    public string Description{get;set;}=string.Empty;

    public decimal Price{get;set;}

    public int Stock{get;set;}

    public DateTime CreateDate{get;set;}

    //one to many relationship - one category having multiple products.

    public int Categoryid{get;set;}

    public Category Category {get;set;} = null!;


}