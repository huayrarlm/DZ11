#define DEBUG_ACCOUNT  // Символ условной компиляции

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace tumakov14
{
    public class BankAccount
    {
        // Закрытые поля класса 
        private static long _nextAccountNumber = 0;

        private string _ownerAccount;
        public string OwnerAccount
        {
            get { return _ownerAccount; }

            private set
            {
                if (value == string.Empty || string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Ошибка: имя держателя счета не может быть пустым");
                }
                else
                {
                    _ownerAccount = value.Trim();
                }
            }
        }

        private string _accountNumber;
        public decimal _balance{ get; private set; }
        private BankScore _accountType{ get;}

        private List<BankTransaction> _transactions;

        public static long GenerateNextAccountNumber()
        {
            _nextAccountNumber++;
            return _nextAccountNumber;
        }


        internal BankAccount()
        {
            _accountNumber = GenerateNextAccountNumber().ToString();
            _balance = 0;
            _accountType = BankScore.Текущий;
            _transactions = new List<BankTransaction>();
            _transactions.Add(new BankTransaction(_balance, "Начальный баланс"));

        }

        internal BankAccount(string owner, BankScore type, decimal balance)
        {
            _accountNumber = GenerateNextAccountNumber().ToString();
            _ownerAccount= owner;
            _accountType = type;
            _balance = balance;
            _transactions = new List<BankTransaction>();
            _transactions.Add(new BankTransaction(balance, "Начальный баланс"));
        }

        // Метод с условным атрибутом
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("\n=== ДЕТАЛИ БАНКОВСКОГО СЧЕТА (DEBUG) ===");
            Console.WriteLine($"Время дампа: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            Console.WriteLine($"Номер счета: {_accountNumber}");
            Console.WriteLine($"Тип счета: {_accountType}");
            Console.WriteLine($"Держатель счета: {_ownerAccount}");
            Console.WriteLine($"Баланс: {_balance}");
            Console.WriteLine($"Количество транзакций: {_transactions.Count}");

            if (_transactions.Count > 0)
            {
                Console.WriteLine("\nПоследние 5 транзакций:");
                int start = Math.Max(0, _transactions.Count - 5);
                for (int i = start; i < _transactions.Count; i++)
                {
                    Console.WriteLine($"  [{i}] {_transactions[i]}");
                }
            }

            Console.WriteLine("=== КОНЕЦ ДЕТАЛЕЙ ===\n");
        }


        //МЕТОДЫ ДЛЯ СРАВНЕНИЯ ИНФОРМАЦИИ БАНКОВСКИХ СЧЕТОВ(ЗАДАНИЕ 12.1)!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

        public static bool operator == (BankAccount account1, BankAccount account2)
        {
            if (ReferenceEquals(account1, account2))
                return true;

            if (account1 is null || account2 is null)
                return false;
            return account1._accountNumber == account2._accountNumber && account1._balance == account2._balance && 
                account1._accountType == account2._accountType;
        }
        public static bool operator != (BankAccount account1, BankAccount account2)
        {
            return account1._accountNumber != account2._accountNumber && account1._balance != account2._balance &&
                account1._accountType != account2._accountType;
        }
        public override bool Equals(object obj)
        {
            if (obj is BankAccount account)
            {
                return this == account;
            }
            else
            {
                return false;
            }
        }
        public override int GetHashCode()
        {
            return (_accountNumber + _balance + _accountType).GetHashCode();
        }

        // Переопределение метода ToString
        public override string ToString()
        {
            return $"Счет: {_accountNumber}, Баланс: {_balance}, Тип счета: {_accountType}";
        }

        //--------------------------------------------------------------------------------------------------//
        //                                  МЕТОДЫ ДЛЯ ОПЕРАЦИЙ СО СЧЁТОМ                                   //
        //--------------------------------------------------------------------------------------------------//

        // Пополнить счет
        public bool Deposit(decimal amount, string description = "Пополнение")
        {
            // Проверка что сумма пополнения положительная
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма пополнения должна быть положительной. Запрошенная сумма: {amount}");
                return false;
            }
            // Увеличиваем баланс
            _balance += amount;
            _transactions.Add(new BankTransaction(amount, description));
                
            Console.WriteLine($"Успешно пополнено: {amount}. Новый баланс: {_balance}");
            return true;
        }

        // Снять со счета
        public bool Withdraw(decimal amount, string description = "Снятие")
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма снятия должна быть положительной. Запрошенная сумма: {amount}");
                return false;
            }
            if (amount > _balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств. Запрошено: {amount}, доступно: {_balance}");
                return false;
            }

            _balance -= amount;
            _transactions.Add(new BankTransaction(amount, description));

            Console.WriteLine($"Успешно снято: {amount}. Новый баланс: {_balance}");
            return true;
        }

        public bool MoneyTransfer(BankAccount targetAccount, decimal amount)
        {
            Console.WriteLine($"- Попытка перевода {amount} -");
            Console.WriteLine($"Со счета: {_accountNumber}");
            Console.WriteLine($"На счет: {targetAccount._accountNumber}");

            // Проверка что сумма перевода положительная
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма перевода должна быть положительной");
                return false;
            }

            // Проверка что на текущем счете достаточно средств
            if (amount > _balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств для перевода. Запрошено: {amount}, доступно: {_balance}");
                return false;
            }

            // Проверка что целевой счет существует
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка: Целевой счет не существует");
                return false;
            }

            _balance -= amount;

            targetAccount._balance += amount;
            Console.WriteLine($"Перевод успешно выполнен!");
            Console.WriteLine($"Баланс счета {_accountNumber}: {_balance}");
            Console.WriteLine($"Баланс счета {targetAccount._accountNumber}: {targetAccount._balance}");
            return true;
        }

        public BankTransaction this[int index]
        {
            get
            {
                // Проверка, чтобы не выйти за границы списка
                if (index < 0 || index >= _transactions.Count)
                {
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона транзакций");
                }
                return _transactions[index];
            }
        }

        // МЕТОДЫ ДЛЯ ВЫВОДА ИНФОРМАЦИИ
        public void PrintAccountInfo()
        {
            Console.WriteLine("\n=== Информация о банковском счете ===");
            Console.WriteLine($"Номер счета: {_accountNumber}");
            Console.WriteLine($"Баланс: {_balance}");
            Console.WriteLine($"Тип счета: {_accountType}");
            Console.WriteLine("=====================================");
        }
    }
}
