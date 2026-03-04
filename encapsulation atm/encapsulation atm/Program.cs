using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    

    namespace ATM_Machine
    {
        public class BankAccount
        {
            private decimal balance;

            public BankAccount()
            {
                balance = 0;
            }

            public void Deposit(decimal amount)
            {
                if (amount > 0)
                {
                    balance += amount;
                    Console.WriteLine($"Deposited: {amount}");
                    Console.WriteLine($"Current Balance: {balance}");
                }
                else
                {
                    Console.WriteLine("Deposit amount must be positive.");
                }
            }

            public void Withdraw(decimal amount)
            {
                if (amount > 0 && amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Withdrawn: {amount}");
                    Console.WriteLine($"Remaining Balance: {balance}");
                }
                else
                {
                    Console.WriteLine("Insufficient balance or invalid amount.");
                }
            }

            public void CheckBalance()
            {
                Console.WriteLine($"Current Balance: {balance}");
            }
        }
        internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount bankAccount = new BankAccount();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== ATM Machine ===");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Check Balance");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter deposit amount: ");
                        decimal depositAmount = Convert.ToDecimal(Console.ReadLine());
                        bankAccount.Deposit(depositAmount);
                        break;

                    case 2:
                        Console.Write("Enter withdraw amount: ");
                        decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
                        bankAccount.Withdraw(withdrawAmount);
                        break;

                    case 3:
                        bankAccount.CheckBalance();
                        break;

                    case 4:
                        running = false;
                        Console.WriteLine("Thank you for using the ATM!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }
    }
}
      
    

