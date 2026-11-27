
public class BonusPayment : IPaymentMethod
{
    private readonly Customer customer;

    public string Name => "Bonus";

    public BonusPayment(Customer customer)
    {
        this.customer = customer ??
            throw new ArgumentNullException(nameof(customer));
    }

    public bool Pay(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid payment amount.");
            return false;
        }

        Console.WriteLine(
            $"Customer: {customer.FullName}");

        Console.WriteLine(
            $"Current bonus balance: {customer.BonusBalance:F2} AZN");

        Console.WriteLine(
            $"Payment amount: {amount:F2} AZN");

        if (!customer.DeductBonus(amount))
        {
            Console.WriteLine(
                "Bonus payment rejected.");

            Console.WriteLine(
                "Insufficient bonus balance.");

            return false;
        }

        Console.WriteLine(
            "Bonus payment successful.");

        Console.WriteLine(
            $"Remaining bonus balance: {customer.BonusBalance:F2} AZN");

        return true;
    }
}
