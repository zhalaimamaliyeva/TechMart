
public class Customer : IEntity
{
    private static int nextId = 1;

    public int Id { get; private set; }

    public string FullName { get; private set; }

    public string Email { get; private set; }

    public decimal BonusBalance { get; private set; }

    public Customer(
        string fullName,
        string email,
        decimal bonusBalance = 0m)
    {
        if (string.IsNullOrWhiteSpace(fullName) ||
            fullName.Trim().Length < 2)
        {
            throw new ArgumentException(
                "Customer name must have at least 2 characters.");
        }

        if (string.IsNullOrWhiteSpace(email) ||
            !System.Net.Mail.MailAddress.TryCreate(
                email.Trim(), out _))
        {
            throw new ArgumentException(
                "Invalid email address.");
        }

        if (bonusBalance < 0)
        {
            throw new ArgumentException(
                "Bonus balance cannot be negative.");
        }

        Id = nextId++;
        FullName = fullName.Trim();
        Email = email.Trim();

        BonusBalance = Math.Round(
            bonusBalance, 2,
            MidpointRounding.AwayFromZero);
    }

    public void AddBonus(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Bonus amount must be greater than zero.");
        }

        BonusBalance = Math.Round(
            BonusBalance + amount, 2,
            MidpointRounding.AwayFromZero);
    }

    public bool DeductBonus(decimal amount)
    {
        amount = Math.Round(
            amount, 2,
            MidpointRounding.AwayFromZero);

        if (amount <= 0 || amount > BonusBalance)
        {
            return false;
        }

        BonusBalance -= amount;

        return true;
    }

    public override string ToString()
    {
        return $"ID: {Id} | Name: {FullName} | " +
               $"Email: {Email} | " +
               $"Bonus Balance: {BonusBalance:F2} AZN";
    }
}
