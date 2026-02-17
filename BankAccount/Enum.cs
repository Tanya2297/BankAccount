using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    enum AccountType
    {
        Checking,    // Текущий счет
        Deposit,     // Депозитный счет
        Savings,     // Сберегательный счет (добавлен для примера)
        Credit       // Кредитный счет (добавлен для примера)
    }

    internal class Enum
    {
        static void Main(string[] args)
        {

            // Создание двух переменных перечисляемого типа
            AccountType account1 = AccountType.Checking;
            AccountType account2 = AccountType.Deposit;

            // Вывод значений переменных на экран
            Console.WriteLine("Тип первого счета: " + account1);
            Console.WriteLine($"Тип второго счета: {account2}");

            // Дополнительный пример: использование ToString() и получение числового значения
            Console.WriteLine("\nДополнительная информация:");
            Console.WriteLine("Первый счет (как строка): " + account1.ToString());
            Console.WriteLine("Второй счет (числовое значение): " + (int)account2);

        }
    }
}
