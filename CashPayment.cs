
public class CashPayment : IPaymentMethod
{
    public string Name => "Cash";

    public bool Pay(decimal amount)
    {
        Console.WriteLine(
            $"Cash payment: {amount:F2} AZN");

        Console.WriteLine("Commission: 0.00 AZN");

        Console.WriteLine(
            "Cash payment successful.");

        return true;
    }
}
