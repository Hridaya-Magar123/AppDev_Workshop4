public class BankAccount
{
    public string AccountNumber;
    public double Balance;

    // Constructor
    public BankAccount(string accNumber, double initialBalance)
    {
        AccountNumber = accNumber;
        Balance = initialBalance;
    }

    public void ShowBalance()
    {
        Console.WriteLine("Account: " + AccountNumber);
        Console.WriteLine("Balance: Rs." + Balance);
    }
}

class Program
{
    static void Main()
    {
        // Constructing an object of BankAccount
        BankAccount myAccount = new BankAccount("23xx9810", 15000.0);
        myAccount.ShowBalance();
    }
}
