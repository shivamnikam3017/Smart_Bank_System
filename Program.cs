
class Program
{
    static void Main(string[] args)
    {
        // 🔶 Savings Account
        Console.WriteLine("----- Savings Account -----");
        SavingsAccount sa = new SavingsAccount("Shivam", 10000, 5);
        sa.DisplayInfo();
        sa.Deposit(2000);
        sa.Withdraw(3000);
        Console.WriteLine($"Interest Earned: {sa.CalculateInterest()}");
        sa.DisplayInfo();

        Console.WriteLine();

        // 🔶 Current Account
        Console.WriteLine("----- Current Account -----");
        CurrentAccount ca = new CurrentAccount("Rahul", 5000, 2000);
        ca.DisplayInfo();
        ca.Deposit(1000);
        ca.Withdraw(6500); // uses overdraft
        ca.DisplayInfo();

        Console.WriteLine();

        // 🔶 Salary Account
        Console.WriteLine("----- Salary Account -----");
        SalaryAccount sal = new SalaryAccount("Amit", 15000);
        sal.DisplayInfo();
        sal.Deposit(3000);
        sal.AddBonusPercentage(10); // 10% bonus
        sal.Withdraw(5000);
        sal.DisplayInfo();

        Console.WriteLine();

        //  Polymorphism Demo (VERY IMPORTANT)
        Console.WriteLine("----- Polymorphism Demo -----");

        BankAccount acc1 = new SavingsAccount("User1", 8000, 4);
        BankAccount acc2 = new CurrentAccount("User2", 4000, 1500);
        BankAccount acc3 = new SalaryAccount("User3", 12000);

        acc1.DisplayInfo();
        acc2.DisplayInfo();
        acc3.DisplayInfo();
    }
}
