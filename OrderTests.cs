
public static class OrderTests
{
    public static void Run()
    {
        Customer customer = new Customer(
            "Ali Aliyev", "ali@gmail.com", 100m);

        Product product = new ElectronicProduct(
            "Test Laptop", "TEST001", 3000m, 10, 36);

        Order order = new Order(customer);

        order.AddProduct(product, 2);

        Console.WriteLine("\n=== TEST 1: Card payment ===");

        order.ConfirmAndPay(new CardPayment());

        Console.WriteLine($"Status: {order.Status}");
        Console.WriteLine($"Stock: {product.StockQuantity}");

        Console.WriteLine("\n=== TEST 2: Bonus payment ===");

        order.ConfirmAndPay(new BonusPayment(customer));

        Console.WriteLine($"Status: {order.Status}");
        Console.WriteLine($"Stock: {product.StockQuantity}");
        Console.WriteLine($"Bonus: {customer.BonusBalance}");

        Console.WriteLine("\n=== TEST 3: Cash payment ===");

        order.ConfirmAndPay(new CashPayment());

        Console.WriteLine($"Status: {order.Status}");
        Console.WriteLine($"Stock: {product.StockQuantity}");

        Console.WriteLine("\n=== TEST 4: Cancel order ===");

        order.Cancel();

        Console.WriteLine($"Status: {order.Status}");
        Console.WriteLine($"Stock: {product.StockQuantity}");

        Console.WriteLine("\n=== TEST 5: Cancel again ===");

        order.Cancel();

        Console.WriteLine($"Status: {order.Status}");
        Console.WriteLine($"Stock: {product.StockQuantity}");

        Console.WriteLine("\n=== TEST 6: Successful bonus payment ===");

        Product bonusProduct = new ClothingProduct(
            "Test T-Shirt", "TEST002", 50m, 5, "M", "Black");

        Order bonusOrder = new Order(customer);

        bonusOrder.AddProduct(bonusProduct, 1);
        bonusOrder.ConfirmAndPay(new BonusPayment(customer));

        Console.WriteLine($"Status: {bonusOrder.Status}");
        Console.WriteLine($"Stock: {bonusProduct.StockQuantity}");
        Console.WriteLine($"Bonus: {customer.BonusBalance}");
    }
}
