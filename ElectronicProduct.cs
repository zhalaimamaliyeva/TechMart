
public class ElectronicProduct : Product
{
    private int warrantyMonths;

    public int WarrantyMonths
    {
        get { return warrantyMonths; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(WarrantyMonths),
                    "Warranty months cannot be negative.");
            }

            warrantyMonths = value;
        }
    }

    public ElectronicProduct(
        string name,
        string sku,
        decimal price,
        int stockQuantity,
        int warrantyMonths)
        : base(name, sku, price, stockQuantity)
    {
        WarrantyMonths = warrantyMonths;
    }

    public override string GetCategory()
    {
        return "Electronics";
    }

    public override decimal GetDiscountPercentage()
    {
        if (WarrantyMonths > 24)
        {
            return 0m;
        }

        return 5m;
    }

    public override string GetDescription()
    {
        return base.GetDescription() +
               $" | Warranty: {WarrantyMonths} months";
    }
}
