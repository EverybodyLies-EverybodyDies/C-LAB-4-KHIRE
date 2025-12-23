public class FixedDeposit : BankDeposit
{
    public FixedDeposit(string owner, decimal amount, int months)
        : base(owner, amount, months) { }

    public override decimal CalculateProfit()
    {
        return Amount * 0.1m * Months / 12;
    }
}
