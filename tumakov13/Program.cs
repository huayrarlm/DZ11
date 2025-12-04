using System;

namespace tumakov13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 1");
            //Счет 1
            BankAccount account1 = new BankAccount(BankScore.Текущий, 50000m);
            Console.WriteLine("Счет 1:");
            account1.PrintAccountInfo();
            //Счет 2
            BankAccount account2 = new BankAccount(BankScore.Кредитный, 400000m);
            Console.WriteLine("Счет 2:");
            account2.PrintAccountInfo();
            //Счет 3
            BankAccount account3 = new BankAccount(BankScore.Сберегательный, 500m);
            Console.WriteLine("Счет 3:");
            account3.PrintAccountInfo();

            Console.WriteLine("\n--- Операции пополнения и снятия ---");

            // Пополнение счета 1
            account1.Deposit(1500m);

            // Снятие со счета 2    
            account2.Withdraw(2000m);

            // Попытка снять больше чем есть на счете 3     
            account3.Withdraw(10000m);


            Console.WriteLine("Упражнение 2");
            //Счет 1
            BankAccount account = new BankAccount(BankScore.Текущий, 50000m);
            Console.WriteLine("Счет 1:");
            account1.PrintAccountInfo();


            account.Deposit(500, "Зарплата");
            account.Withdraw(200, "Оплата услуг");
            account.Deposit(300, "Перевод от друга");

            Console.WriteLine("История операций:");
            // Доступ к отдельным транзакциям через индексатор
            Console.WriteLine($"Первая операция: {account[0]}");
            Console.WriteLine($"Вторая операция: {account[1]}");
            Console.WriteLine($"Третья операция: {account[2]}");
            Console.WriteLine($"Четвертая операция: {account[3]}");


            Console.WriteLine("\nУпражнение 3");

            Building building1 = new Building(45.5, 10, 110, 4);
            Building building2 = new Building(52, 15, 150, 5);

            Console.WriteLine("\nИнформация о созданных зданиях:");
            building1.PrintInfo();
            Console.WriteLine();
            building2.PrintInfo();
            Console.WriteLine();


            Console.WriteLine("\nУпражнение 4");
            var buildings = new IndexBuilds(
                new Building(35.2, 8, 85, 3),
                new Building(42.7, 12, 120, 5),
                new Building(28.9, 6, 65, 2),
                new Building(50.1, 15, 150, 7),
                new Building(38.4, 9, 95, 4),
                new Building(55.3, 18, 180, 9),
                new Building(32.6, 7, 75, 3),
                new Building(47.8, 13, 135, 6),
                new Building(40.0, 10, 105, 5),
                new Building(60.5, 20, 200, 10)
            );
            // Перебор всех зданий через индексатор
            Console.WriteLine("Все здания в коллекции:");
            Console.WriteLine("=======================");
            for (int i = 0; i < 10; i++)
            {
                // Используем индексатор вместо обращения к массиву
                Console.WriteLine($"{i + 1}. {buildings[i]}");
            }

            Console.WriteLine("\n" + new string('=', 50) + "\n");

        }
    }
}
