
public abstract class Product : IEntity
{
    private static int nextId = 1;

    private int id;
    private string name = "";
    private string sku = "";
    private decimal price;
    private int stockQuantity;

    public int Id
    {
        get { return id; }
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) ||
                value.Trim().Length < 2)
            {
                throw new ArgumentException(
                    "Product name must have at least 2 characters.");
            }

            name = value.Trim();
        }
    }

    public string Sku
    {
        get { return sku; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "SKU cannot be empty.");
            }

            sku = value.Trim();
        }
    }

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Price),
                    "Price must be greater than zero.");
            }

            price = value;
        }
    }

    public int StockQuantity
    {
        get { return stockQuantity; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(StockQuantity),
                    "Stock quantity cannot be negative.");
            }

            stockQuantity = value;
        }
    }

    protected Product(
        string name,
        string sku,
        decimal price,
        int stockQuantity)
    {
        Name = name;
        Sku = sku;
        Price = price;
        StockQuantity = stockQuantity;

        id = nextId;
        nextId++;
    }

    public abstract string GetCategory();

    public virtual decimal GetDiscountPercentage()
    {
        return 0m;
    }
    public virtual bool CanBeSold()
    {
        return true;
    }

    public decimal FinalPrice
    {
        get
        {
            return Price * (1 - GetDiscountPercentage() / 100m);
        }
    }

    public virtual string GetDescription()
    {
        return $"ID: {Id} | Name: {Name} | SKU: {Sku} | " +
               $"Category: {GetCategory()} | Price: {Price} AZN | " +
               $"Discount: {GetDiscountPercentage()}% | " +
               $"Final Price: {FinalPrice} AZN | Stock: {StockQuantity}";
    }

    public override string ToString()
    {
        return GetDescription();
    }
}
