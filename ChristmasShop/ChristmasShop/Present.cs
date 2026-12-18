namespace ChristmasShop;

public class Present
{
    public string Name { get; set; }
    private double _price;
    public double Price
    {
        get { return _price; }
        set 
        {
            if (value < 0)
               throw new Exception("Price cannot be negative"); 
            else
                _price = value;
        }
    }

    public Present(double price, string name)
    {
        Price = price;
        Name = name;
    }

    public override string ToString()
    {
        return $"present: {Name}, price: {Price}";
    }
}