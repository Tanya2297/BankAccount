using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountWithStructure
{
    internal struct BankAccount
    {
        // Поля структуры
        public long accNo;
        public decimal accBalance;
        public AccountType accType;

        // Конструктор для удобной инициализации
        public BankAccount(long accountNumber, decimal balance, AccountType type)
        {
            accNo = accountNumber;
            accBalance = balance;
            accType = type;
        }

        // Метод для вывода информации о счете
        public void DisplayAccountInfo()
        {
            Console.WriteLine("=== Информация о банковском счете ===");
            Console.WriteLine($"Номер счета: { accNo }");
            Console.WriteLine($"Баланс: { accBalance } C"); // :C – формат валюты
            Console.WriteLine($"Тип счета: { accType }");
            //Console.WriteLine($"Числовой код типа: { (int)accType }");
            Console.WriteLine($"Числовой код типа: {(int)accType + 1}");
        }

    }
}
