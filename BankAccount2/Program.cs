using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount2
{

    internal class Program
    {
        static void Main(string[] args)
        {
            // Новая функциональность: выбор типа депозита
            Console.WriteLine("\n=== Выбор типа депозита ===");
            Console.WriteLine("Доступные типы счетов:");

            // Получаем все значения перечисления один раз для оптимизации
            Array accountTypes = Enum.GetValues(typeof(AccountType));

            // Вывод всех доступных типов счетов
            int index = 1;
            foreach (AccountType type in accountTypes)
            {
                Console.WriteLine($"{index}. {type}");
                index++;
            }

            // Запрос выбора у пользователя
            Console.Write("\nВыберите номер типа счета для нового депозита: \n");

            try
            {
                int choice = int.Parse(Console.ReadLine());

                // Проверка корректности введенного номера
                if (choice >= 1 && choice <= accountTypes.Length)
                {
                    // Преобразование выбора в тип счета (индексация с 0)
                    AccountType selectedType = (AccountType)(choice - 1);

                    Console.WriteLine($"\n✅ Вы выбрали: {selectedType}");
                    //Console.WriteLine($"Числовое значение: {(int)selectedType}");
                    Console.WriteLine($"Числовое значение: {(int)choice}");

                    // Дополнительная информация о выбранном типе
                    switch (selectedType)
                    {
                        // Исходные типы
                        case AccountType.Checking:
                            Console.WriteLine("Описание: Текущий счет для ежедневных операций");
                            break;
                        case AccountType.Deposit:
                            Console.WriteLine("Описание: Срочный вклад с фиксированной ставкой (базовый)");
                            break;
                        case AccountType.Savings:
                            Console.WriteLine("Описание: Накопительный счет с процентами (классический)");
                            break;
                        case AccountType.Credit:
                            Console.WriteLine("Описание: Кредитный счет с установленным лимитом");
                            break;
                        case AccountType.Investment:
                            Console.WriteLine("Описание: Инвестиционный счет для ценных бумаг");
                            break;

                        // Классические депозиты
                        case AccountType.FixedTermDeposit:
                            Console.WriteLine("Описание: Срочный депозит с фиксированной ставкой на определённый срок");
                            break;
                        case AccountType.SavingsAccount:
                            Console.WriteLine("Описание: Накопительный счет с возможностью пополнения и снятия");
                            break;
                        case AccountType.PensionDeposit:
                            Console.WriteLine("Описание: Пенсионный депозит с повышенной ставкой для пенсионеров");
                            break;

                        // Счета с особыми условиями
                        case AccountType.StudentDeposit:
                            Console.WriteLine("Описание: Студенческий депозит с льготными условиями");
                            break;
                        case AccountType.ChildDeposit:
                            Console.WriteLine("Описание: Детский депозит для накопления на будущее ребёнка");
                            break;
                        case AccountType.MultiCurrencyDeposit:
                            Console.WriteLine("Описание: Мультивалютный депозит для хранения средств в разных валютах");
                            break;

                        // Инвестиционные депозиты
                        case AccountType.StructuredDeposit:
                            Console.WriteLine("Описание: Структурированный депозит с защитой капитала и возможностью доп. дохода");
                            break;
                        case AccountType.IndexLinkedDeposit:
                            Console.WriteLine("Описание: Индексный депозит, доходность которого привязана к биржевому индексу");
                            break;

                        // Специальные программы
                        case AccountType.CouponDeposit:
                            Console.WriteLine("Описание: Купонный депозит с периодической выплатой процентов");
                            break;
                        case AccountType.CapitalizationDeposit:
                            Console.WriteLine("Описание: Депозит с капитализацией процентов (проценты на проценты)");
                            break;
                        case AccountType.TargetDeposit:
                            Console.WriteLine("Описание: Целевой депозит для накопления на конкретную цель");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("❌ Ошибка: выбран неверный номер! Введите число от 1 до " + accountTypes.Length);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("❌ Ошибка: введите корректное целое число!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("❌ Ошибка: число слишком велико или слишком мало!");
            }

            Console.WriteLine("\nНажмите любую клавишу для закрытия...");
            Console.ReadKey();
        }
    }
}
