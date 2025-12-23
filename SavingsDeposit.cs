public class SavingsDeposit : BankDeposit
{
    public SavingsDeposit(string owner, decimal amount, int months)
        : base(owner, amount, months) { }

    public override decimal CalculateProfit()
    {
        return Amount * 0.07m * Months / 12;
    }
}
