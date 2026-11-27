
public class FoodProduct : Product
{
    private DateTime expiryDate;

    public DateTime ExpiryDate
    {
        get { return expiryDate; }
        set
        {
            expiryDate = value.Date;
        }
    }

    public FoodProduct(
        string name,
        string sku,
        decimal price,
        int stockQuantity,
        DateTime expiryDate)
        : base(name, sku, price, stockQuantity)
    {
        ExpiryDate = expiryDate;
    }

    public override string GetCategory()
    {
        return "Food";
    }

    public bool IsExpired()
    {
        return ExpiryDate < DateTime.Today;
    }
    public override bool CanBeSold()
    {
        return !IsExpired();
        
    }

    public override decimal GetDiscountPercentage()
    {
        if (IsExpired())
        {
            return 0m;
        }

        int daysRemaining =
            (ExpiryDate - DateTime.Today).Days;

        if (daysRemaining <= 3)
        {
            return 50m;
        }

        return 0m;
    }

    public override string GetDescription()
    {
        string status = IsExpired()
            ? "Expired - Cannot be sold"
            : "Available";

        return base.GetDescription() +
               $" | Expiry Date: {ExpiryDate:yyyy-MM-dd}" +
               $" | Status: {status}";
    }
}
