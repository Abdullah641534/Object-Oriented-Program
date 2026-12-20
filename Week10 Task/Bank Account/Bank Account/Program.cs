using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account
{
    abstract class Bankaccount
    {
        protected string Accountno;
        protected double balance;
        protected Bankaccount(string accountno, double balance)
        {
            this.Accountno = accountno;
            this.balance = balance;
        }
        protected void setAccountno(string accountno)
        {
            this.Accountno = accountno;
        }
        protected void setbalance(double balance)
        {
            this.balance= balance;
        }
        public void deposit(double amount)
        {
            if(balance <= 0)
            {
                Console.WriteLine("Reject");
            }
            else
            {
                balance += amount;
                Console.WriteLine(Accountno + "Deposit " + amount + ":Balance: " + balance);
            }
            
        }
        public abstract bool Withdraw(double amount);
    }
    interface IProfitBearing
    {
        double CalculateProfit();
    }
    class SavingsAccount : Bankaccount, IProfitBearing
    {
        public SavingsAccount(string accountno, double balance) : base(accountno,balance)
        {

        }
        public override bool Withdraw(double amount)
        {
            if(amount <= 0 || balance -amount >= 500)
            {
                balance-= amount;
                Console.WriteLine(Accountno + ": withdraw " + amount + ": Balance: " + balance );
                return true;
            }
            else
            {
                Console.WriteLine("Paise Nahi Ha");
                return false;
            }
        }
        public double CalculateProfit()
        {
            return balance * 0.08f;
        }
    }
    class CurrentAccount : Bankaccount
    {
        public CurrentAccount(string accountno, double balance) : base (accountno,balance)
        {

        }
        public override bool Withdraw(double amount)
        {
            if(amount >0 && balance - amount >= -1000)
            {
                balance -= amount;
                Console.WriteLine(Accountno + ": Withdraw " + amount + ": Balance: " + balance);
                return true;
            }
            else
            {
                Console.WriteLine("Paise nhi ha");
                return false;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Bankaccount> account=new List<Bankaccount>();
            account.Add(new SavingsAccount("GA_31",0));
            account.Add(new CurrentAccount("LA-55", 100));
            foreach(var acc in account)
            {
                acc.deposit(1000);
                acc.Withdraw(300);
                acc.deposit(500);
                acc.Withdraw(100);
                SavingsAccount s1 = new SavingsAccount("GA_31",120);
                Console.WriteLine("Profit: "+ s1.CalculateProfit());
            }
        }
    }
}
