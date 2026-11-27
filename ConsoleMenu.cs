
using System.Globalization;

public class ConsoleMenu
{
    private readonly Inventory inventory;

    private readonly IRepository<Customer> customerRepository =
        new InMemoryRepository<Customer>();

    private readonly IRepository<Order> orderRepository =
        new InMemoryRepository<Order>();

    public ConsoleMenu(Inventory inventory)
    {
        this.inventory = inventory;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== TECHMART MENU =====");

            Console.WriteLine("\n--- PRODUCT MANAGEMENT ---");
            Console.WriteLine("1. Show all products");
            Console.WriteLine("2. Add product");
            Console.WriteLine("3. Search product");
            Console.WriteLine("4. Increase stock");
            Console.WriteLine("5. Decrease stock");
            Console.WriteLine("6. Low stock products");

            Console.WriteLine("\n--- CUSTOMER MANAGEMENT ---");
            Console.WriteLine("7. Register customer");
            Console.WriteLine("8. Show all customers");

            Console.WriteLine("\n--- ORDER MANAGEMENT ---");
            Console.WriteLine("9. Create new order");
            Console.WriteLine("10. Add product to order");
            Console.WriteLine("11. Remove product from order");
            Console.WriteLine("12. Confirm and pay order");
            Console.WriteLine("13. Cancel order");
            Console.WriteLine("14. Show all orders");

            Console.WriteLine("\n0. Exit");
            Console.Write("Choose an option: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                return;
            }

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input! Enter a number.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        ShowAllProducts();
                        break;

                    case 2:
                        AddProduct();
                        break;

                    case 3:
                        SearchProduct();
                        break;

                    case 4:
                        IncreaseStock();
                        break;

                    case 5:
                        DecreaseStock();
                        break;

                    case 6:
                        ShowLowStockProducts();
                        break;

                    case 7:
                        RegisterCustomer();
                        break;

                    case 8:
                        ShowAllCustomers();
                        break;

                    case 9:
                        CreateOrder();
                        break;

                    case 10:
                        AddProductToOrder();
                        break;

                    case 11:
                        RemoveProductFromOrder();
                        break;

                    case 12:
                        ConfirmAndPayOrder();
                        break;

                    case 13:
                        CancelOrder();
                        break;

                    case 14:
                        ShowAllOrders();
                        break;

                    case 0:
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine(
                            "Invalid option! Please choose 0-14.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is OverflowException)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private void ShowAllProducts()
    {
        Console.WriteLine("\n===== ALL PRODUCTS =====");

        List<Product> products = inventory.GetAllProducts();

        if (products.Count == 0)
        {
            Console.WriteLine("No products found.");
            return;
        }

        foreach (Product product in products)
        {
            Console.WriteLine(product);
        }
    }

    private void AddProduct()
    {
        Console.WriteLine("\n===== ADD PRODUCT =====");

        Console.WriteLine("1. Electronics");
        Console.WriteLine("2. Food");
        Console.WriteLine("3. Clothing");

        string category = ReadText("Choose category: ");

        if (category != "1" &&
            category != "2" &&
            category != "3")
        {
            Console.WriteLine("Invalid product category!");
            return;
        }

        string name = ReadText("Enter product name: ");
        string sku = ReadText("Enter SKU: ");

        decimal price = ReadDecimal("Enter price: ");

        if (price <= 0)
        {
            throw new ArgumentException(
                "Price must be greater than zero.");
        }

        int stock = ReadInt("Enter stock quantity: ", 0);

        Product product;

        switch (category)
        {
            case "1":
                int warrantyMonths = ReadInt(
                    "Enter warranty months: ", 0);

                product = new ElectronicProduct(
                    name, sku, price, stock, warrantyMonths);

                break;

            case "2":
                string dateInput = ReadText(
                    "Enter expiry date (yyyy-MM-dd): ");

                if (!DateTime.TryParseExact(
                    dateInput,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime expiryDate))
                {
                    throw new ArgumentException(
                        "Invalid date! Use yyyy-MM-dd.");
                }

                product = new FoodProduct(
                    name, sku, price, stock, expiryDate);

                break;

            case "3":
                string size = ReadText("Enter size: ");
                string color = ReadText("Enter color: ");

                product = new ClothingProduct(
                    name, sku, price, stock, size, color);

                break;

            default:
                return;
        }

        inventory.AddProduct(product);

        Console.WriteLine("Product added successfully!");
    }

    private void SearchProduct()
    {
        Console.WriteLine("\n===== SEARCH PRODUCT =====");

        Console.WriteLine("1. Search by ID");
        Console.WriteLine("2. Search by SKU");
        Console.WriteLine("3. Search by Name");

        string choice = ReadText("Choose search type: ");

        switch (choice)
        {
            case "1":
            {
                int id = ReadInt("Enter product ID: ");

                Product? product =
                    inventory.GetProductById(id);

                Console.WriteLine(
                    product == null
                        ? "Product not found."
                        : product.ToString());

                break;
            }

            case "2":
            {
                string sku = ReadText("Enter SKU: ");

                Product? product =
                    inventory.GetProductBySku(sku);

                Console.WriteLine(
                    product == null
                        ? "Product not found."
                        : product.ToString());

                break;
            }

            case "3":
            {
                string name = ReadText(
                    "Enter product name: ");

                List<Product> results =
                    inventory.SearchByName(name);

                if (results.Count == 0)
                {
                    Console.WriteLine(
                        "No matching products found.");
                    return;
                }

                foreach (Product product in results)
                {
                    Console.WriteLine(product);
                }

                break;
            }

            default:
                Console.WriteLine("Invalid search option!");
                break;
        }
    }

    private void IncreaseStock()
    {
        Console.WriteLine("\n===== INCREASE STOCK =====");

        int id = ReadInt("Enter product ID: ");

        int quantity = ReadInt("Enter quantity to add: ");

        inventory.IncreaseStock(id, quantity);

        Console.WriteLine("Stock increased successfully!");

        Console.WriteLine(inventory.GetProductById(id));
    }

    private void DecreaseStock()
    {
        Console.WriteLine("\n===== DECREASE STOCK =====");

        int id = ReadInt("Enter product ID: ");

        int quantity = ReadInt("Enter quantity to remove: ");

        inventory.DecreaseStock(id, quantity);

        Console.WriteLine("Stock decreased successfully!");

        Console.WriteLine(inventory.GetProductById(id));
    }

    private void ShowLowStockProducts()
    {
        Console.WriteLine("\n===== LOW STOCK PRODUCTS =====");

        int threshold = ReadInt(
            "Enter stock threshold: ", 0);

        List<Product> products =
            inventory.GetLowStockProducts(threshold);

        if (products.Count == 0)
        {
            Console.WriteLine("No low stock products found.");
            return;
        }

        foreach (Product product in products)
        {
            Console.WriteLine(product);
        }
    }

    private void RegisterCustomer()
    {
        Console.WriteLine("\n===== REGISTER CUSTOMER =====");

        string fullName = ReadText("Enter full name: ");

        string email = ReadText("Enter email: ");

        decimal bonusBalance = ReadDecimal(
            "Enter initial bonus balance: ");

        Customer customer = new Customer(
            fullName, email, bonusBalance);

        customerRepository.Add(customer);

        Console.WriteLine("Customer registered successfully!");

        Console.WriteLine(customer);
    }

    private void ShowAllCustomers()
    {
        Console.WriteLine("\n===== ALL CUSTOMERS =====");

        List<Customer> customers =
            customerRepository.GetAll();

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            return;
        }

        foreach (Customer customer in customers)
        {
            Console.WriteLine(customer);
        }
    }

    private void CreateOrder()
    {
        Console.WriteLine("\n===== CREATE ORDER =====");

        if (customerRepository.GetAll().Count == 0)
        {
            Console.WriteLine(
                "Register a customer first.");
            return;
        }

        ShowAllCustomers();

        int customerId = ReadInt("Enter customer ID: ");

        Customer? customer =
            customerRepository.GetById(customerId);

        if (customer == null)
        {
            Console.WriteLine("Customer not found.");
            return;
        }

        Order order = new Order(customer);

        orderRepository.Add(order);

        Console.WriteLine("Order created successfully!");

        Console.WriteLine(order);
    }

    private void AddProductToOrder()
    {
        Console.WriteLine("\n===== ADD PRODUCT TO ORDER =====");

        Order order = FindOrder();

        if (order.Status != OrderStatus.New)
        {
            Console.WriteLine(
                "Only new orders can be modified.");
            return;
        }

        ShowAllProducts();

        int productId = ReadInt("Enter product ID: ");

        Product? product =
            inventory.GetProductById(productId);

        if (product == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        int quantity = ReadInt("Enter quantity: ");

        order.AddProduct(product, quantity);

        ShowOrderDetails(order);
    }

    private void RemoveProductFromOrder()
    {
        Console.WriteLine(
            "\n===== REMOVE PRODUCT FROM ORDER =====");

        Order order = FindOrder();

        if (order.Status != OrderStatus.New)
        {
            Console.WriteLine(
                "Only new orders can be modified.");
            return;
        }

        ShowOrderDetails(order);

        int productId = ReadInt("Enter product ID: ");

        order.RemoveProduct(productId);

        ShowOrderDetails(order);
    }

    private void ConfirmAndPayOrder()
    {
        Console.WriteLine(
            "\n===== CONFIRM AND PAY ORDER =====");

        Order order = FindOrder();

        if (order.Status != OrderStatus.New)
        {
            Console.WriteLine(
                "Only new orders can be paid.");
            return;
        }

        if (order.Items.Count == 0)
        {
            Console.WriteLine("Order is empty.");
            return;
        }

        ShowOrderDetails(order);

        Console.WriteLine("\nSelect payment method:");
        Console.WriteLine("1. Cash");
        Console.WriteLine("2. Card (2% commission)");
        Console.WriteLine("3. Bonus");

        string choice = ReadText("Choose payment method: ");

        IPaymentMethod paymentMethod;

        switch (choice)
        {
            case "1":
                paymentMethod = new CashPayment();
                break;

            case "2":
                paymentMethod = new CardPayment();
                break;

            case "3":
                paymentMethod =
                    new BonusPayment(order.Customer);
                break;

            default:
                Console.WriteLine(
                    "Invalid payment method!");
                return;
        }

        bool success = order.ConfirmAndPay(paymentMethod);

        if (success)
        {
            Console.WriteLine(
                "Order completed successfully!");
        }

        ShowOrderDetails(order);
    }

    private void CancelOrder()
    {
        Console.WriteLine("\n===== CANCEL ORDER =====");

        Order order = FindOrder();

        order.Cancel();

        ShowOrderDetails(order);
    }

    private void ShowAllOrders()
    {
        Console.WriteLine("\n===== ALL ORDERS =====");

        List<Order> orders = orderRepository.GetAll();

        if (orders.Count == 0)
        {
            Console.WriteLine("No orders found.");
            return;
        }

        foreach (Order order in orders)
        {
            ShowOrderDetails(order);
        }
    }

    private void ShowOrderDetails(Order order)
    {
        Console.WriteLine("\n-----------------------------");

        Console.WriteLine(order);

        if (order.Items.Count == 0)
        {
            Console.WriteLine("No products in this order.");
        }
        else
        {
            foreach (OrderItem item in order.Items)
            {
                Console.WriteLine(
                    $"Product ID: {item.Product.Id} | {item}");
            }
        }

        Console.WriteLine(
            $"Order total: {order.CalculateTotal():F2} AZN");

        Console.WriteLine("-----------------------------");
    }

    private Order FindOrder()
    {
        int orderId = ReadInt("Enter order ID: ");

        Order? order = orderRepository.GetById(orderId);

        if (order == null)
        {
            throw new ArgumentException("Order not found.");
        }

        return order;
    }

    private string ReadText(string message)
    {
        Console.Write(message);

        return Console.ReadLine()?.Trim() ?? "";
    }

    private int ReadInt(string message, int minimum = 1)
    {
        string input = ReadText(message);

        if (!int.TryParse(input, out int value) ||
            value < minimum)
        {
            throw new ArgumentException(
                $"Invalid number! Minimum value is {minimum}.");
        }

        return value;
    }

    private decimal ReadDecimal(string message)
    {
        string input = ReadText(message);

        input = input.Replace(',', '.');

        if (!decimal.TryParse(
            input,
            NumberStyles.AllowLeadingSign |
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal value))
        {
            throw new ArgumentException(
                "Invalid decimal number.");
        }

        return value;
    }
}
