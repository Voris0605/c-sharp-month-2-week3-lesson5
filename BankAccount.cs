public abstract class BankAccount : EntityBase
{
    protected string? AccountNumber {get;set;}

    protected decimal Balance {get;set;}

    public BankAccount() {}

    public BankAccount(string a, decimal b)
    {
        AccountNumber = a;
        Balance = b;
    }
    public void Deposit(decimal amount)
    {
        System.Console.WriteLine("");
    }
    public Withdraw(decimal amount)
    {
        System.Console.WriteLine();
    }
    public decimal CalculateMonthlyFree
}