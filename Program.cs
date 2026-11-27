
Console.WriteLine("Welcome to TechMart!");

Inventory inventory = new Inventory();

// Add sample electronic products
inventory.AddProduct(new ElectronicProduct(
    "iPhone 16", "IPH016", 1800m, 12, 12));

inventory.AddProduct(new ElectronicProduct(
    "Samsung S25", "SAM025", 2100m, 8, 24));

inventory.AddProduct(new ElectronicProduct(
    "MacBook Air", "MAC001", 2500m, 5, 36));

inventory.AddProduct(new ElectronicProduct(
    "AirPods Pro", "AIR002", 450m, 20, 12));

inventory.AddProduct(new ElectronicProduct(
    "iPad Air", "IPD003", 1300m, 10, 24));

inventory.AddProduct(new ElectronicProduct(
    "USB-C Adapter", "USB001", 35m, 3, 6));

inventory.AddProduct(new ElectronicProduct(
    "Charging Cable", "CBL001", 20m, 15, 6));

inventory.AddProduct(new ElectronicProduct(
    "Wireless Mouse", "MOU001", 60m, 7, 12));

inventory.AddProduct(new ElectronicProduct(
    "Keyboard", "KEY001", 90m, 4, 12));

inventory.AddProduct(new ElectronicProduct(
    "Power Bank", "PWB001", 75m, 9, 12));

// Add sample food products
inventory.AddProduct(new FoodProduct(
    "Milk", "MLK001", 4m, 20, DateTime.Today.AddDays(2)));

inventory.AddProduct(new FoodProduct(
    "Cheese", "CHS001", 8m, 15, DateTime.Today.AddDays(7)));

inventory.AddProduct(new FoodProduct(
    "Yogurt", "YGT001", 3m, 10, DateTime.Today.AddDays(-1)));

// Add sample clothing products
inventory.AddProduct(new ClothingProduct(
    "T-Shirt", "TSH001", 40m, 25, "M", "Black"));

inventory.AddProduct(new ClothingProduct(
    "Jeans", "JNS001", 80m, 12, "L", "Blue"));

// Start console menu
ConsoleMenu menu = new ConsoleMenu(inventory);

menu.Run();
