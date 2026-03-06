//import the namespace
using ICICIBank.SavingsBanking;

//create a child namespace called "SavingsBanking" in a parent namespace called "ICICIBank"
namespace ICICIBank.SavingsBanking
{
    class BankAccount
    {
        public void Deposit()
        {
            System.Console.WriteLine("ICICIBank.SavingsBanking.BankAccount.Deposit");
        }
    }
}

namespace UsingExample
{
    class Program
    {
        static void Main()
        {

            //create object;
            //access "BankAccount" class directly,
            //as it is already imported above.
            //old way of calling the namespace with classname
            ICICIBank.SavingsBanking. BankAccount c1 = new ICICIBank.SavingsBanking.BankAccount();
            //without namespace we can call like this. 
            BankAccount c2 = new BankAccount();
            //call the method
            c1.Deposit();
            c2.Deposit();

            System.Console.ReadKey();
        }
    }
}

