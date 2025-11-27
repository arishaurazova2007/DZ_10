using System;
using System.Collections;
using System.Collections.Generic;
namespace Tumakov11
{
    internal class BankAccount
    {
        private static int _lastNumber = 1;//начальный номер
        private int _accountNumber;
        private decimal _balance;
        private AccountType _type;
        private Queue<BankTransaction> transactions = new Queue<BankTransaction>();
        // Свойства
        public int AccountNumber { get; set; }// Свойство для номера счета
        public decimal Balance { get; set; }// Свойство для баланса счета
        public AccountType Type { get; set; }// Свойство для типа счета
        // Конструкторы
        internal BankAccount()
        {
            _accountNumber = GenerateAccountNumber();
            _balance = 0;
            _type = AccountType.Текущий;
        }
        internal BankAccount(decimal balance)
        {
            _accountNumber = GenerateAccountNumber();
            _balance = balance;
            _type = AccountType.Текущий;
        }
        internal BankAccount(AccountType type)
        {
            _accountNumber = GenerateAccountNumber();
            _balance = 0;
            _type = type;
        }
        internal BankAccount(decimal balance, AccountType type)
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
            if (amount <= _balance)
            {
                _balance -= amount;
                Console.WriteLine($"Со счёта {_accountNumber} снято {amount} руб.");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Номер счёта: {_accountNumber}, Тип: {_type}, Баланс: {_balance} руб.");
        }
        public override string ToString()
        {
            return $"Счёт {_accountNumber}: {_type}, баланс = {_balance:C}";
        }
    }
}