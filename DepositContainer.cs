using System.Collections.Generic;
using System.Linq;

public class DepositContainer
{
    private List<BankDeposit> deposits = new();

    public void Add(BankDeposit deposit)
    {
        deposits.Add(deposit);
    }

    public void Remove(int index)
    {
        if (index >= 0 && index < deposits.Count)
            deposits.RemoveAt(index);
    }

    public List<BankDeposit> GetAll()
    {
        return deposits;
    }

    public decimal TotalProfit()
    {
        return deposits.Sum(d => d.CalculateProfit());
    }
}
