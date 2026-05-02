using System;

class BankAccount
{
    private string accountHolder;
    protected double balance;

    public BankAccount(string accountHolder, double balance)
    {
        this.accountHolder = accountHolder;
        this.balance = balance >= 0 ? balance : 0; // Ensure balance is non-negative
    }
    public virtual void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive.");

        }
        else
        {
            balance += amount;
            Console.WriteLine($"Deposited {amount} to {accountHolder}");
        }
        
    }
    public virtual void Withdraw(double amount)
    {
        if(amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient Balance.");
        }
        else
        {
            balance -= amount;
            Console.WriteLine($"Withdraw {amount} from {accountHolder}");
        }
    }
    
    public double GetBalance()
    {
        return balance;
    }
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Account Holder: {accountHolder}");
        Console.WriteLine($"Balance: {balance}");
    }
}

class SavingsAccount : BankAccount
{
    private double interestRate;

    public SavingsAccount(string accountHolder, double balance, double interestRate)
        : base(accountHolder, balance)
    {
        this.interestRate = interestRate;
    }
    public double CalculateInterest()
    {
        return GetBalance() * interestRate / 100;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Account Type: Savings Account");
        Console.WriteLine($"Interest Rate: {interestRate}");
    }
}
class CurrentAccount : BankAccount
    {
        private double overdraftLimit;
        public CurrentAccount(string accountHolder, double balance, double overdraftLimit)
            : base(accountHolder, balance)
        {
            this.overdraftLimit = overdraftLimit;
        }
        public override void Withdraw(double amount)
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Withdrawal amount must be positive.");
                }
                else if (amount > balance + overdraftLimit)
                {
                    Console.WriteLine("Insufficient Balance and Overdraft Limit.");
                }
                else
                {
                    balance -= amount;
                    Console.WriteLine($"Withdraw {amount} from {GetBalance()}");
                }
            } 
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Account Type: Current Account");
            Console.WriteLine($"Overdraft Limit: {overdraftLimit}");
        }
    }

class SalaryAccount : BankAccount
{ 
    public SalaryAccount(string accountHolder, double balance)
        : base(accountHolder, balance)
    {}
    public void AddBonusPercentage(double bonus)
    {
        if (bonus <= 0)
        {
            Console.WriteLine("Bonus amount must be positive.");
        }
        else
        {   double bounusamount = balance * bonus /100;
            balance += bounusamount;
            Console.WriteLine($"Added bonus of {bounusamount} to {GetBalance()}");
        }
    }
     public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Account Type: Salary Account");
        
    }
}
