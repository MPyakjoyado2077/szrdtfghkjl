public class BankAccount
{
    private string _accountzer;
    private decimal _balance;
    public BankAccount(string accountzer,decimal balance)
    {
        _accountzer=accountzer;
        _balance=balance;
    }
    public void Deposit (decimal amount)
    {
        _balance+=amount;
        System.Console.WriteLine(_balance);
    }
    public void WithDraw(decimal amount)
    {
    if (_balance > amount)
        {
            _balance-=amount;
        }
        else 
        {
            System.Console.WriteLine($"operate failed");
        }
    }
    public void ShowBalance()
    {
        System.Console.WriteLine(_balance);
    }
}