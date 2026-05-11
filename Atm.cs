namespace AtmApp;

public class Atm
{
    private int _balance;
    private readonly object _lock = new object();

    public Atm(int initialBalance = 0)
    {
        _balance = initialBalance;
    }

    public void Deposit(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        lock (_lock)
        {
            _balance += amount;
            Console.WriteLine($"[DEPOSIT] +{amount}, Balance: {_balance}");
        }
    }

    public void Withdraw(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        lock (_lock)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                Console.WriteLine($"[WITHDRAW] -{amount}, Balance: {_balance}");
            }
            else
            {
                Console.WriteLine($"[REJECTED] Withdraw {amount}, Insufficient funds. Balance: {_balance}");
            }
        }
    }

    public int GetBalance()
    {
        lock (_lock)
        {
            return _balance;
        }
    }
}