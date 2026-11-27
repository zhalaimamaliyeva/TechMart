
public class ClothingProduct : Product
{
    private string size = "";
    private string color = "";

    public string Size
    {
        get { return size; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Size cannot be empty.");
            }

            size = value.Trim();
        }
    }

    public string Color
    {
        get { return color; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Color cannot be empty.");
            }

            color = value.Trim();
        }
    }

    public ClothingProduct(
        string name,
        string sku,
        decimal price,
        int stockQuantity,
        string size,
        string color)
        : base(name, sku, price, stockQuantity)
    {
        Size = size;
        Color = color;
    }

    public override string GetCategory()
    {
        return "Clothing";
    }

    public override decimal GetDiscountPercentage()
    {
        return 30m;
    }

    public override string GetDescription()
    {
        return base.GetDescription() +
               $" | Size: {Size} | Color: {Color}";
    }
}
