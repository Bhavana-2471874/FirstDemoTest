// See https://aka.ms/new-console-template for more information

using System;
using System.Reflection.Metadata.Ecma335;

class Bank
{
    // Customer details
    public string CustomerName=" ";
    public int CustomerId = 0;
    public int cust
    {
        get
        {
            return this.CustomerId;
        }
        set
        {
            this.CustomerId= value;
        }
    }

    // Method to accept customer details
    public void AcceptCustomerDetails()
    {
        Console.Write("Enter Customer ID: ");
        CustomerId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Customer Name: ");
        CustomerName = Console.ReadLine();
    }

    // Method to print customer details
    public void PrintCustomerDetails()
    {
        Console.WriteLine("Customer ID   : " + CustomerId);
        Console.WriteLine("Customer Name : " + CustomerName);
    }

    // Method to add account details
    public void AddAccountDetails()
    {
        Console.Write("Enter Account Type (Savings / Current): ");
        string accountType = Console.ReadLine();
        Console.WriteLine("Account Created: " + accountType);
    }
}

// Savings Account class
class Savings
{
    public double Balance;

    public void Deposit()
    {
        Console.Write("Enter amount to deposit: ");
        double amount = Convert.ToDouble(Console.ReadLine());
        Balance = Balance + amount;
        Console.WriteLine("Balance after deposit: " + Balance);
    }

    public void Withdrawal()
    {
        Console.Write("Enter amount to withdraw: ");
        double amount = Convert.ToDouble(Console.ReadLine());
        Balance = Balance - amount;
        Console.WriteLine("Balance after withdrawal: " + Balance);
    }
}

// Current Account class
class CurrentAccount
{
    public double Balance;

    public void Deposit()
    {
        Console.Write("Enter amount to deposit: ");
        double amount = Convert.ToDouble(Console.ReadLine());
        Balance = Balance + amount;
        Console.WriteLine("Balance after deposit: " + Balance);
    }

    public void Withdrawal()
    {
        Console.Write("Enter amount to withdraw: ");
        double amount = Convert.ToDouble(Console.ReadLine());
        Balance = Balance - amount;
        Console.WriteLine("Balance after withdrawal: " + Balance);
    }
}

class Program
{
    static void Main()
    {
        Bank bank = new Bank();
        bank.AcceptCustomerDetails();
        bank.PrintCustomerDetails();
        bank.AddAccountDetails();

        Console.WriteLine("\n--- Savings Account ---");
        Savings savings = new Savings();
        savings.Deposit();
        savings.Withdrawal();

        Console.WriteLine("\n--- Current Account ---");
        CurrentAccount current = new CurrentAccount();
        current.Deposit();
        current.Withdrawal();

        Console.WriteLine("\nProgram Finished");
    }
}
