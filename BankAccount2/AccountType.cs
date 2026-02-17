using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount2
{
    internal enum AccountType
    {
        // Исходные типы
        Checking,    // Текущий счет
        Deposit,     // Депозитный счет
        Savings,     // Сберегательный счет
        Credit,      // Кредитный счет
        Investment,   // Инвестиционный счет

        // Классические депозиты
        FixedTermDeposit,   // Срочный депозит
        SavingsAccount,     // Накопительный счет
        PensionDeposit,     // Пенсионный депозит

        // Счета с особыми условиями
        StudentDeposit,     // Студенческий депозит
        ChildDeposit,       // Детский депозит
        MultiCurrencyDeposit, // Мультивалютный депозит

        // Инвестиционные депозиты
        StructuredDeposit,  // Структурированный депозит
        IndexLinkedDeposit, // Индексный депозит

        // Специальные программы
        CouponDeposit,      // "Купонный" депозит
        CapitalizationDeposit, // Депозит с капитализацией
        TargetDeposit       // Целевой депозит
    }
}
