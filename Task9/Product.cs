public record Product
{
    public int Id{get;set;}
    public double Price {get;set;}
    public Product (int id,double price)
    {
        this.Id=id;
        this.Price=price;
    }
    public bool  IsProduct()
    {Id=Id;
    Price=Price;
    return true;    }

}