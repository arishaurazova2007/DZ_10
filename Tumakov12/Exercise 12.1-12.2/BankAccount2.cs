using System;
namespace Tumakov12
{
    internal class BankAccount2
    {
        internal class BankAccount
        {
            private static int _lastNumber = 1;
            private int _accountNumber;
            private decimal _balance;
            private AccountType _type;
            internal BankAccount(decimal balance = 0, AccountType type = AccountType.Текущий)
            {
                _accountNumber = GenerateAccountNumber();
                _balance = balance;
                _type = type;
            }
            private static int GenerateAccountNumber()
            {
                return ++_lastNumber;
            }
            public void Deposit(decimal amount)
            {
                _balance += amount;
                Console.WriteLine($"На счёт {_accountNumber} зачислено {amount} руб.");
            }
            public void Withdraw(decimal amount)
            {
                if (amount <= _balance) _balance -= amount;
            }
            // Оператор ==
            public static bool operator ==(BankAccount account1, BankAccount account2)
            {
                // Если оба null - равны
                if (account1 is null && account2 is null)
                    return true;

                // Если один null - не равны
                if (account1 is null || account2 is null)
                    return false;

                // Сравниваем все поля
                return account1._accountNumber == account2._accountNumber && account1._type == account2._type && account1._balance == account2._balance;
            }
            // Оператор !=
            public static bool operator !=(BankAccount account1, BankAccount account2)
            {
                return !(account1 == account2);
            }
            // Метод Equals
            public override bool Equals(object obj)
            {
                // Если obj null или не BankAccount - не равны
                if (obj == null || !(obj is BankAccount))
                    return false;

                BankAccount other = (BankAccount)obj;
                return this == other;
            }
            // Метод GetHashCode
            public override int GetHashCode()
            {
                return _accountNumber.GetHashCode() + _balance.GetHashCode();
            }
            // Метод ToString
            public override string ToString()
            {
                return $"Счет: {_accountNumber}, Баланс: {_balance} руб.";
            }
        }
    }
}
