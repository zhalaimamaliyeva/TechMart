
public class OrderItem
{
    public Product Product { get; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; }

    public decimal LineTotal
    {
        get
        {
            return Math.Round(
                UnitPrice * Quantity,
                2,
                MidpointRounding.AwayFromZero);
        }
    }

    public OrderItem(Product product, int quantity)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        if (!product.CanBeSold())
        {
            throw new InvalidOperationException(
                "This product cannot be sold.");
        }

        if (quantity > product.StockQuantity)
        {
            throw new InvalidOperationException(
                "Not enough stock.");
        }

        Product = product;
        Quantity = quantity;

        UnitPrice = Math.Round(
            product.FinalPrice,
            2,
            MidpointRounding.AwayFromZero);
    }

    internal void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        if (!Product.CanBeSold())
        {
            throw new InvalidOperationException(
                "This product cannot be sold.");
        }

        int newQuantity = checked(Quantity + quantity);

        if (newQuantity > Product.StockQuantity)
        {
            throw new InvalidOperationException(
                "Not enough stock.");
        }

        Quantity = newQuantity;
    }

    public override string ToString()
    {
        return $"{Product.Name} | " +
               $"Quantity: {Quantity} | " +
               $"Unit Price: {UnitPrice:F2} AZN | " +
               $"Total: {LineTotal:F2} AZN";
    }
}
