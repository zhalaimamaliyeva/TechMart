
public class CardPayment : IPaymentMethod
{
    public string Name => "Card";

    private const decimal CommissionRate = 0.02m;

    private const decimal PaymentLimit = 5000m;

    public bool Pay(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid payment amount.");
            return false;
        }

        decimal commission = Math.Round(
            amount * CommissionRate,
            2,
            MidpointRounding.AwayFromZero);

        decimal totalAmount = amount + commission;

        if (totalAmount > PaymentLimit)
        {
            Console.WriteLine(
                "Card payment rejected.");

            Console.WriteLine(
                "Payment limit is 5000 AZN.");

            return false;
        }

        Console.WriteLine(
            $"Order amount: {amount:F2} AZN");

        Console.WriteLine(
            $"Commission (2%): {commission:F2} AZN");

        Console.WriteLine(
            $"Total payment: {totalAmount:F2} AZN");

        Console.WriteLine(
            "Card payment successful.");

        return true;
    }
}
