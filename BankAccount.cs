using System;

class BankAccount
{
    private string accountNumber;
    private string holderName;
    private double balance;

    public BankAccount(string accountNumber, string holderName, double balance)
    {
        this.accountNumber = accountNumber;
        this.holderName = holderName;
        this.balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Amount Deposited Successfully.");
        }
        else
        {
            Console.WriteLine("Invalid Deposit Amount.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid Withdrawal Amount.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient Balance.");
        }
        else
        {
            balance -= amount;
            Console.WriteLine("Amount Withdrawn Successfully.");
        }
    }

    public void DisplayAccountDetails()
    {
        Console.WriteLine("\n--- Account Details ---");
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Holder Name: " + holderName);
        Console.WriteLine("Balance: " + balance);
    }
}

class Bank
{
    static void Main(String[] args)
    {
        Console.Write("Enter Account Number: ");
        string accNo = Console.ReadLine();

        Console.Write("Enter Holder Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Initial Balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        BankAccount account = new BankAccount(accNo, name, balance);

        Console.Write("\nEnter Deposit Amount: ");
        double deposit = Convert.ToDouble(Console.ReadLine());
        account.Deposit(deposit);

        Console.Write("Enter Withdrawal Amount: ");
        double withdraw = Convert.ToDouble(Console.ReadLine());
        account.Withdraw(withdraw);

        account.DisplayAccountDetails();
    }
}