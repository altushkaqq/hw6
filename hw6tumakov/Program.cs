using ClassTumakov;
using Tumakov_enumTask1;

namespace hw6tumakov
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задание 1\n");
            var acc = new BankAccount();
            acc.SetAccNum("36259183674526913847");
            acc.SetBalance(4200.42m);
            acc.SetAccType(AccountType.Current);
            acc.PrintAccinfo();
            Console.WriteLine();
            Console.WriteLine("Задание 2\n");
            var account = new AccountOfBank();
            account.SetBalance(42000.42m);
            account.SetAccType(AccountType.Savings);
            account.PrintAccInfo();
            Console.WriteLine();
            Console.WriteLine("Задание 3\n");
            var account1 = new BankAcc();
            account1.SetBalance(2100.21m);
            account1.SetAccountType(AccountType.Current);
            account1.PrintAccinfo();
            try
            {
                account1.Deposit(420m);
                account1.Withdraw(550m);
                account1.Withdraw(15000.50m);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine($"Ваш баланс: {account1.GetBalance()}");
            Console.WriteLine();
            Console.WriteLine("Домашнее задание 1\n");
            Building building = new Building(42.5, 16, 240, 5);
            building.PrintBuildingInfo();
        }
    }
}