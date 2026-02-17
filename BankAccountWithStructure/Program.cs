using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountWithStructure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение: Структура для банковских счетов");
            Console.WriteLine(" ===========================================\n");

            // Ввод номера счета
            long accountNumber = 0;
            bool validInput = false;
            while (!validInput)
            {
                Console.Write("Введите номер счета (целое число): ");
                string input = Console.ReadLine();
                if (long.TryParse(input, out accountNumber))
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректное целое число!");
                }
            }

            // Ввод баланса
            decimal balance = 0;
            validInput = false;
            while (!validInput)
            {
                Console.Write("Введите баланс счета (например, 1500.50): ");
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out balance))
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректное десятичное число!");
                }
            }

            // Выбор типа счета
            Console.WriteLine("\nДоступные типы счетов:");
            Array accountTypes = Enum.GetValues(typeof(AccountType));
            int index = 1;
            foreach (AccountType type in accountTypes)
            {
                Console.WriteLine($"{index}. {type}");
                index++;
            }

            AccountType selectedType = AccountType.Checking; // значение по умолчанию
            validInput = false;
            while (!validInput)
            {
                Console.Write("\nВыберите номер типа счета: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= accountTypes.Length)
                {
                    selectedType = (AccountType)(choice - 1);
                    validInput = true;
                }
                else
                {
                    Console.WriteLine($"Ошибка: введите число от 1 до {accountTypes.Length}!");
                }
            }

            // Создание экземпляра структуры (вариант с конструктором)
            BankAccount myAccount = new BankAccount(accountNumber, balance, selectedType);

            // Альтернативный вариант без конструктора (раскомментируйте при желании)
            // BankAccount myAccount;
            // myAccount.accNo = accountNumber;
            // myAccount.accBalance = balance;
            // myAccount.accType = selectedType;

            // Вывод информации о счете
            myAccount.DisplayAccountInfo();

            Console.WriteLine("\n Нажмите любую клавишу для завершения…");
            Console.ReadKey();

        }
    }
}
