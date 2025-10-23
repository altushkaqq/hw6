using Tumakov_enumTask1;

namespace ClassTumakov
{
    public class BankAccount
    {
        private string _accNum;
        private decimal _balance;
        private AccountType _accType;
        public BankAccount()
        {

        }
        public BankAccount(string accNum, decimal balance, AccountType accType)
        {
            _accNum = accNum;
            _balance = balance;
            _accType = accType;
        }
        public void SetAccNum(string accNum)
        {
            if (string.IsNullOrWhiteSpace(accNum))
            {
                throw new ArgumentException("Номер счета не может быть пустым");
            }
            _accNum = accNum;
        }
        public void SetBalance(decimal balance)
        {
            if (balance < 0)
            {
                throw new ArgumentException("Баланс не может быть отрицательным");
            }
            _balance = balance;
        }
        public void SetAccType(AccountType accType)
        {
            _accType=accType;
        }
        public string GetAccNum()
        {
            return _accNum;
        }
        public decimal GetBalance()
        {
            return _balance;
        }
        public AccountType GetAccType()
        {
            return _accType;
        }
        public void PrintAccinfo()
        {
            Console.WriteLine("Информация о банковском счёте:");
            Console.WriteLine($"Номер счёта: {_accNum}");
            Console.WriteLine($"Баланс: {_balance}");
            Console.WriteLine($"Тип счёта: {_accType}");
        }
    }
}