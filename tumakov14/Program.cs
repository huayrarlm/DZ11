#define DEBUG_ACCOUNT  // Символ условной компиляции

using System;
using tumakov14_;


namespace tumakov14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 1");
            Console.WriteLine("Тестирование условного атрибута DEBUG_ACCOUNT");

            // Создание счета
            BankAccount account = new BankAccount("Рамзес", BankScore.Текущий, 5000m);

            // Выполняем операции
            account.Deposit(10000, "Зарплата");
            account.Withdraw(2000, "Покупка в магазине");
            account.Deposit(500, "Перевод от друга");
            account.Withdraw(190, "Обед");
            account.Deposit(30, "Возврат долга");

            // Стандартный вывод
            Console.WriteLine("\n--- Стандартный вывод информации ---");
            account.PrintAccountInfo();

            // Вызов метода с условным атрибутом
            Console.WriteLine("\n--- Вызов метода DumpToScreen() ---");
            account.DumpToScreen();


            Console.WriteLine("Упражнение 3");
            //DOMASHNEE_ZADANIE_14.1
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 14.1 <===========================================");
            Console.WriteLine("ПОЛЬЗОВАТЕЛЬСКИЙ АТРИБУТ ДЛЯ КЛАССА BUILDING\n");

            // ЧАСТЬ 1: ТЕСТИРОВАНИЕ АТРИБУТА
            Console.WriteLine("--- ТЕСТИРОВАНИЕ АТРИБУТА ---");

            // Получаем информацию об атрибуте класса Building
            PrintClassDeveloperInfo(typeof(Building));

            // Получаем информацию об атрибуте класса TestBuilding
            PrintClassDeveloperInfo(typeof(TestBuilding));

            // Подробная информация об атрибутах
            PrintDetailedAttributeInfo(typeof(Building));

            // ЧАСТЬ 2: ТЕСТИРОВАНИЕ РАБОТЫ КЛАССА BUILDING
            Console.WriteLine("\n\n--- ТЕСТИРОВАНИЕ РАБОТЫ КЛАССА BUILDING ---");

            // Создаем несколько зданий
            Building building1 = new Building(25.5, 9, 72, 3);
            Building building2 = new Building(45.0, 15, 120, 4);

            Console.WriteLine("\nЗдание 1:");
            building1.PrintInfo();
            building1.PrintInfo();

            Console.WriteLine("\nЗдание 2:");
            building2.PrintInfo();
            building2.PrintInfo();

            // Демонстрация работы свойств
            Console.WriteLine("\n--- ДЕМОНСТРАЦИЯ РАБОТЫ СВОЙСТВ ---");

            Console.WriteLine("Изменение свойств здания 1:");
            Console.WriteLine($"До: Высота = {building1.PropertiesHeight} м, Квартир = {building1.PropertiesApartnebts}");

            building1.PropertiesHeight = 27.0;
            building1.PropertiesApartnebts = 81;

            Console.WriteLine($"После: Высота = {building1.PropertiesHeight} м, Квартир = {building1.PropertiesApartnebts}");
            Console.WriteLine($"Новая высота этажа: {building1.FloorHeight()} м");

            // Проверка валидации в свойствах
            Console.WriteLine("\n--- ПРОВЕРКА ВАЛИДАЦИИ В СВОЙСТВАХ ---");

            try
            {
                building1.PropertiesHeight = -1111; // Попытка установить отрицательную высоту
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при установке высоты: {ex.Message}");
            }

            try
            {
                building1.PropertiesFloors = 0; // Попытка установить 0 этажей
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при установке этажей: {ex.Message}");
            }

            // ЧАСТЬ 3: РАБОТА С НАСЛЕДОВАННЫМ КЛАССОМ
            Console.WriteLine("\n\n--- ТЕСТИРОВАНИЕ НАСЛЕДОВАННОГО КЛАССА ---");

            TestBuilding testBuilding = new TestBuilding(30.0, 10, 100, 2, "Обычный дом");

            // Выводим информацию об атрибуте
            PrintClassDeveloperInfo(typeof(TestBuilding));

            // Работа со свойствами унаследованного класса
            Console.WriteLine("\nИнформация о тестовом здании:");
            testBuilding.PrintInfo();
            Console.WriteLine($"Тип здания: {testBuilding.BuildingType}");

            // ЧАСТЬ 4: СТАТИЧЕСКИЕ СВОЙСТВА
            Console.WriteLine("\n\n--- СТАТИЧЕСКИЕ СВОЙСТВА ---");
            Console.WriteLine($"Всего создано зданий: {Building.PropertiesLastBuildingNumber}");

            // Создаем еще одно здание
            Building building3 = new Building(18.0, 6, 36, 1);
            Console.WriteLine($"После создания нового здания: {Building.PropertiesLastBuildingNumber}");

            // ЧАСТЬ 5: ИСПОЛЬЗОВАНИЕ РЕФЛЕКСИИ ДЛЯ АВТОМАТИЧЕСКОГО АНАЛИЗА
            Console.WriteLine("\n\n--- АВТОМАТИЧЕСКИЙ АНАЛИЗ КЛАССОВ ЧЕРЕЗ РЕФЛЕКСИЮ ---");

            // Массив классов для анализа
            Type[] classesToAnalyze = { typeof(Building), typeof(TestBuilding) };

            foreach (Type classType in classesToAnalyze)
            {
                Console.WriteLine($"\nАнализ класса: {classType.Name}");
                Console.WriteLine($"Пространство имен: {classType.Namespace}");
                Console.WriteLine($"Родительский класс: {classType.BaseType?.Name ?? "(нет)"}");

                // Проверяем наличие атрибута
                var devAttr = Attribute.GetCustomAttribute(classType, typeof(DeveloperInfoAttribute)) as DeveloperInfoAttribute;
                if (devAttr != null)
                {
                    Console.WriteLine($"Разработано: {devAttr.DeveloperName} ({devAttr.Organization})");
                    Console.WriteLine($"Версия: {devAttr.Version}, Дата: {devAttr.CreationDate:dd.MM.yyyy}");
                }

                // Получаем свойства класса
                var properties = classType.GetProperties();
                Console.WriteLine($"Свойств: {properties.Length}");
            }


            Console.WriteLine("Упражнение 2");
            Console.WriteLine("Тестирование пользовательского атрибута DeveloperInfoAttribute");

            // Создаем объект рационального числа
            RationalNumber r1 = new RationalNumber(1, 2);
            RationalNumber r2 = new RationalNumber(3, 4);

            Console.WriteLine($"r1 = {r1}, r2 = {r2}");
            Console.WriteLine($"r1 + r2 = {r1 + r2}");
            Console.WriteLine($"r1 * r2 = {r1 * r2}");

            // Получаем информацию о разработчиках из атрибутов класса
            Console.WriteLine("\n=== Информация о разработчиках класса RationalNumber ===");

            Type rationalNumberType = typeof(RationalNumber);

            // Получаем все атрибуты DeveloperInfoAttribute
            var developerAttributes = rationalNumberType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            if (developerAttributes.Length == 0)
            {
                Console.WriteLine("Атрибуты DeveloperInfo не найдены");
            }
            else
            {
                Console.WriteLine($"Найдено атрибутов DeveloperInfo: {developerAttributes.Length}");

                foreach (DeveloperInfoAttribute attribute in developerAttributes)
                {
                    Console.WriteLine($"Разработчик: {attribute.DeveloperName}, Дата: {attribute.DevelopmentDate}");
                }
            }

            // Создаем еще один класс с атрибутом
            Console.WriteLine("\n=== Тестирование другого класса с атрибутом ===");

            Type simpleCalcType = typeof(SimpleCalculator);
            var simpleCalcAttributes = simpleCalcType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            Console.WriteLine($"Класс: {simpleCalcType.Name}");
            foreach (DeveloperInfoAttribute attribute in simpleCalcAttributes)
            {
                Console.WriteLine($"  Разработчик: {attribute.DeveloperName}, Дата: {attribute.DevelopmentDate}");
            }

            // Метод для получения атрибутов любого класса
            Console.WriteLine("\n=== Метод для получения атрибутов любого класса ===");
            DisplayDeveloperInfo(typeof(RationalNumber));
            DisplayDeveloperInfo(typeof(SimpleCalculator));
            DisplayDeveloperInfo(typeof(Program));

        }
        //----------------------------- МЕТОДЫ ДЛЯ ПОСЛЕДНЕГО ЗАДАНИЯ ДЛЯ ПОЛУЧЕНИЯ ПОДРОБНОЙ ИНФОРМАЦИИ И ПОИСКА АТРИБУТА ------------------------------

        // МЕТОД ДЛЯ ПОЛУЧЕНИЯ ИНФОРМАЦИИ ИЗ АТРИБУТА
        static void PrintClassDeveloperInfo(Type classType)
        {
            Console.WriteLine($"\nАнализ класса: {classType.Name}");
            Console.WriteLine("=================================");

            // Получаем все атрибуты класса
            object[] attributes = classType.GetCustomAttributes(false);

            // Ищем атрибут DeveloperInfoAttribute
            foreach (object attr in attributes)
            {
                if (attr is DeveloperInfoAttribute developerInfo)
                {
                    // Выводим информацию из атрибута
                    developerInfo.PrintInfo();
                    return;
                }
            }

            Console.WriteLine("Атрибут DeveloperInfo не найден");
        }

        // МЕТОД ДЛЯ ПОЛУЧЕНИЯ ПОДРОБНОЙ ИНФОРМАЦИИ ОБ АТРИБУТАХ
        static void PrintDetailedAttributeInfo(Type classType)
        {
            Console.WriteLine($"\nПодробная информация об атрибутах класса {classType.Name}:");
            Console.WriteLine("==========================================================");

            // Получаем все атрибуты
            Attribute[] allAttributes = Attribute.GetCustomAttributes(classType);

            if (allAttributes.Length == 0)
            {
                Console.WriteLine("Класс не имеет атрибутов");
                return;
            }

            Console.WriteLine($"Всего атрибутов: {allAttributes.Length}");

            foreach (Attribute attr in allAttributes)
            {
                Console.WriteLine($"\nТип атрибута: {attr.GetType().Name}");

                if (attr is DeveloperInfoAttribute devAttr)
                {
                    // Используем рефлексию для получения всех свойств
                    Type attrType = devAttr.GetType();
                    var properties = attrType.GetProperties();

                    Console.WriteLine("Свойства атрибута:");
                    foreach (var prop in properties)
                    {
                        try
                        {
                            object value = prop.GetValue(devAttr);
                            Console.WriteLine($"  {prop.Name}: {value}");
                        }
                        catch
                        {
                            Console.WriteLine($"  {prop.Name}: (недоступно)");
                        }
                    }
                }
            }
        }
        static void DisplayDeveloperInfo(Type type)
        {
            var attributes = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            if (attributes.Length == 0)
            {
                Console.WriteLine($"Класс {type.Name}: информация о разработчиках отсутствует");
            }
            else
            {
                Console.WriteLine($"Класс {type.Name}:");
                foreach (DeveloperInfoAttribute attribute in attributes)
                {
                    Console.WriteLine($"  - {attribute.DeveloperName} ({attribute.DevelopmentDate})");
                }
            }
        }
    }
}
