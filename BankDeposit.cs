public abstract class BankDeposit
{
    public string Owner { get; set; }
    public decimal Amount { get; set; }
    public int Months { get; set; }

    protected BankDeposit(string owner, decimal amount, int months)
    {
        Owner = owner;
        Amount = amount;
        Months = months;
    }

    public abstract decimal CalculateProfit();

    public override string ToString()
    {
        return $"{Owner} | Сума: {Amount} | Термін: {Months} міс. | Дохід: {CalculateProfit()}";
    }
}
