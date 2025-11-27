using System;
using System.Collections;
using System.Collections.Generic;
namespace Tumakov11
{
    internal static class BankAccountFactory
    {
        private static Hashtable accounts = new Hashtable();
        // закрытый конструктор
        static BankAccountFactory() { }
        //ФАБРИЧНЫЕ МЕТОДЫ
        //без параметров
        public static int CreateAccount()
        {
            BankAccount acc = new BankAccount();
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }
        //с балансом
        public static int CreateAccount(decimal balance)
        {
            BankAccount acc = new BankAccount(balance);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }
        //с типом
        public static int CreateAccount(AccountType type)
        {
            BankAccount acc = new BankAccount(type);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }
        // с балансом и типом
        public static int CreateAccount(decimal balance, AccountType type)
        {
            BankAccount acc = new BankAccount(balance, type);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }
        //МЕТОД УДАЛЕНИЯ СЧЁТА
        public static bool CloseAccount(int accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
                Console.WriteLine($"Счёт {accountNumber} закрыт и удалён из базы.");
                return true;
            }
            Console.WriteLine("Ошибка: такого счёта не существует!");
            return false;
        }
        // Получить объект счёта по номеру (для теста)
        public static BankAccount GetAccount(int number)
        {
            return accounts[number] as BankAccount;
        }
    }
}
