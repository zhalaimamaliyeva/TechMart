
public class Order : IEntity
{
    private static int nextId = 1;

    private readonly List<OrderItem> items = new();

    public int Id { get; }

    public Customer Customer { get; }

    public IReadOnlyList<OrderItem> Items
        => items.AsReadOnly();

    public OrderStatus Status { get; private set; }

    public DateTime CreatedAt { get; }

    public Order(Customer customer)
    {
        Customer = customer ??
            throw new ArgumentNullException(nameof(customer));

        Id = nextId++;
        Status = OrderStatus.New;
        CreatedAt = DateTime.Now;
    }

    public void AddProduct(Product product, int quantity)
    {
        EnsureNewOrder();

        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        OrderItem? existingItem = items.Find(
            item => item.Product.Id == product.Id);

        if (existingItem != null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            items.Add(new OrderItem(product, quantity));
        }

        Console.WriteLine(
            "Product successfully added to order.");
    }

    public bool RemoveProduct(int productId)
    {
        EnsureNewOrder();

        OrderItem? item = items.Find(
            item => item.Product.Id == productId);

        if (item == null)
        {
            Console.WriteLine(
                "Product not found in order.");

            return false;
        }

        items.Remove(item);

        Console.WriteLine(
            "Product removed from order.");

        return true;
    }

    public decimal CalculateTotal()
    {
        decimal total = 0m;

        foreach (OrderItem item in items)
        {
            total += item.LineTotal;
        }

        return Math.Round(
            total, 2,
            MidpointRounding.AwayFromZero);
    }

    public bool ConfirmAndPay(IPaymentMethod paymentMethod)
    {
        EnsureNewOrder();

        if (paymentMethod == null)
        {
            throw new ArgumentNullException(
                nameof(paymentMethod));
        }

        if (items.Count == 0)
        {
            Console.WriteLine("Order is empty.");
            return false;
        }

        foreach (OrderItem item in items)
        {
            if (!item.Product.CanBeSold())
            {
                Console.WriteLine(
                    $"{item.Product.Name} cannot be sold.");

                return false;
            }

            if (item.Quantity > item.Product.StockQuantity)
            {
                Console.WriteLine(
                    $"Not enough stock for {item.Product.Name}.");

                return false;
            }
        }

        decimal total = CalculateTotal();

        if (!paymentMethod.Pay(total))
        {
            Console.WriteLine(
                "Payment failed. Order remains New.");

            return false;
        }

        foreach (OrderItem item in items)
        {
            item.Product.StockQuantity -= item.Quantity;
        }

        Status = OrderStatus.Paid;

        Console.WriteLine(
            $"Payment successful via {paymentMethod.Name}.");

        Console.WriteLine("Order status: Paid");

        return true;
    }

    public bool Cancel()
    {
        if (Status != OrderStatus.Paid)
        {
            Console.WriteLine(
                "Only paid orders can be cancelled.");

            return false;
        }

        foreach (OrderItem item in items)
        {
            if (item.Product.StockQuantity >
                int.MaxValue - item.Quantity)
            {
                Console.WriteLine(
                    "Stock limit exceeded.");

                return false;
            }
        }

        foreach (OrderItem item in items)
        {
            item.Product.StockQuantity += item.Quantity;
        }

        Status = OrderStatus.Cancelled;

        Console.WriteLine(
            "Order cancelled. Stock restored.");

        return true;
    }

    private void EnsureNewOrder()
    {
        if (Status != OrderStatus.New)
        {
            throw new InvalidOperationException(
                "Only new orders can be modified or paid.");
        }
    }

    public override string ToString()
    {
        return $"Order ID: {Id} | " +
               $"Customer: {Customer.FullName} | " +
               $"Status: {Status} | " +
               $"Total: {CalculateTotal():F2} AZN | " +
               $"Date: {CreatedAt:yyyy-MM-dd HH:mm}";
    }
}
