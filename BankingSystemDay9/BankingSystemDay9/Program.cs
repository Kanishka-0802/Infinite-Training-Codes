using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystemDay9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount a1 = new BankAccount("Ramesh Kumar", "AC101",25000.00m);
            BankAccount a2 = new BankAccount("Suresh Nair", "AC102", 40000.00m);
            BankAccount deposit = a1 + a2;
            BankAccount withdraw = deposit - a1;


            Console.WriteLine($"Account Holder: {a1.AccountHolder}, Account Number: {a1.AccountNumber}, Balance: {a1.Balance}");
            Console.WriteLine($"Account Holder: {a2.AccountHolder}, Account Number: {a2.AccountNumber}, Balance: {a2.Balance}\n");

            Console.WriteLine("Merging accounts(using +):  \n" + deposit+"\n");
            Console.WriteLine($"Comparing balances:\nAC101 < AC102 -> {a1 < a2}\nAC101 == AC102 -> {a1 == a2}\n");

            Console.WriteLine("Withdrawal operation(using -): \n" + withdraw);
            Console.ReadLine();

        }
    }
    public  class BankAccount
    {
        public string AccountNumber { get; set; }
        public string AccountHolder { get; set; }
        public decimal Balance { get; set; }
        public string lastOperator = "";

        public BankAccount( string accountNumber,string accountHolder,decimal balance)
        {
            AccountNumber= accountNumber;
            AccountHolder = accountHolder;
            Balance = balance;

        }
        public static BankAccount operator +(BankAccount a1, BankAccount a2)
        {
            BankAccount result = new BankAccount(a1.AccountNumber,a1.AccountHolder,a1.Balance + a2.Balance);
            result.lastOperator = "Combined Balance : ";
            return result;
        }
        public static bool operator==(BankAccount a1, BankAccount a2)
        {
            return a1.AccountNumber == a2.AccountNumber;
        }
        public static bool operator !=(BankAccount a1, BankAccount a2)
        {
            return !(a1==a2);
        }
        public static bool operator <(BankAccount a1, BankAccount a2)
        {
            return a1.Balance < a2.Balance;
        }

        public static bool operator >(BankAccount a1, BankAccount a2)
        {
            return a1.Balance > a2.Balance;
        }


        public static BankAccount operator -(BankAccount a1, BankAccount a2)
        {
            BankAccount result = new BankAccount(a1.AccountNumber, a1.AccountHolder,a1.Balance - a2.Balance);
            result.lastOperator = "New Balance of Ramesh: ";
            return result;
        }
        public override string ToString()
        {
            return $"{lastOperator} {Balance}";
            
        
        }

    }
   
}
