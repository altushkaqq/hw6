using System.Security.AccessControl;
using Tumakov_enumTask1;

namespace ClassTumakov
{
    public class BankAcc
    {
        private string _accountNumber;
        private decimal _balance;
        private AccountType _accountType;
        private static ulong _lastAccountNumber = 10000000000000000000;
        public BankAcc()
        {
            _accountNumber = GenerateAccountNumber();
            _balance = 0;
            _accountType = AccountType.Current;
        }
        public BankAcc(decimal balance, AccountType accountType)
        {
            _accountNumber = GenerateAccountNumber();
            _balance = balance;
            _accountType = accountType;
        }
        private static string GenerateAccountNumber()
        {
            _lastAccountNumber++;
            return _lastAccountNumber.ToString();
        }
        public void SetBalance(decimal balance)
        {
            if (balance < 0)
            {
                throw new ArgumentException("Баланс не может быть отрицательным");
            }
            else
            {
                _balance = balance;
            }
        }
        public void SetAccountType(AccountType accountType)
        {
            _accountType = accountType;
        }
        public string GetAccountNumber()
        {
            return _accountNumber;
        }
        public decimal GetBalance()
        {
            return _balance;
        }
        public AccountType GetAccountType()
        {
            return _accountType;
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма пополнения должна быть положительной", nameof(amount));
            }
            _balance += amount;
            Console.WriteLine($"Счёт {_accountNumber} успешно пополнен на {amount}.\nВаш баланс: {_balance}");
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма снятия должна быть положительной", nameof(amount));
            }
            if (amount > _balance)
            {
                throw new InvalidOperationException($"Недостаточно средств на счёте. Запрашиваемая сумма: {amount}, доступно: {_balance}");
            }
            _balance -= amount;
            Console.WriteLine($"Со счёта {_accountNumber} успешно снято {amount}.\nНовый баланс: {_balance}");
        }
        public void PrintAccinfo()
        {
            Console.WriteLine("Информация о банковском счёте:");
            Console.WriteLine($"Номер счёта: {_accountNumber}");
            Console.WriteLine($"Баланс: {_balance}");
            Console.WriteLine($"Тип счёта: {_accountType}");
        }
    }
}