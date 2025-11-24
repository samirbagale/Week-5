using System;

class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Constructor
    public BankAccount(string accNo, double initialBalance)
    {
        accountNumber = accNo;

        if (initialBalance <= 0)
        {
            Console.WriteLine("Initial balance must be greater than 0.");
            balance = 1; // Default if invalid
        }
        else
        {
            balance = initialBalance;
        }
    }

    // Public property (get only)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public balance property (private set)
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
            else
                Console.WriteLine("Balance cannot be zero or negative!");
        }
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
            return;
        }

        Balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than 0.");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Insufficient funds!");
            return;
        }

        Balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}
