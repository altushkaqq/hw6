using Tumakov_enumTask1;

namespace ClassTumakov
{
    public class AccountOfBank
    {
        private string _accountNumber;
        private decimal _balance;
        private AccountType _accountType;
        private static ulong _lastAccountNumber = 10000000000000000000;
        public AccountOfBank()
        {
            _accountNumber = GenerateAccNumber();
            _balance = 0;
            _accountType = AccountType.Current;
        }
        public AccountOfBank(decimal balance, AccountType accountType)
        {
            _accountNumber = GenerateAccNumber();
            _balance = balance;
            _accountType = accountType;
        }
        private static string GenerateAccNumber()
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
        public void SetAccType(AccountType accountType)
        {
            _accountType = accountType;
        }
        public string GetAccNumber()
        {
            return _accountNumber;
        }
        public decimal GetBalance()
        {
            return _balance;
        }
        public AccountType GetAccType()
        {
            return _accountType;
        }
        public void PrintAccInfo()
        {
            Console.WriteLine("Информация о банковском счете:");
            Console.WriteLine($"Номер счета: {_accountNumber}");
            Console.WriteLine($"Баланс: {_balance}");
            Console.WriteLine($"Тип счета: {_accountType}");
        }
    }
}