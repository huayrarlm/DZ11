using System;

namespace tumakov13
{
    public class IndexBuilds
    {
        public Building[] ArrayBuilds;

        public IndexBuilds()
        {
            ArrayBuilds = new Building[10];  // Массив на 10 элементов
        }
        public IndexBuilds(params Building[] initialBuildings)
        {
            ArrayBuilds = new Building[10];

            // Копируем переданные здания (не более 10)
            int count = Math.Min(initialBuildings.Length, 10);
            for (int i = 0; i < count; i++)
            {
                ArrayBuilds[i] = initialBuildings[i];
            }
        }

        public Building this[int index]
        {
            get
            {
                // Проверка, чтобы не выйти за границы списка
                if (index < 0 || index >= ArrayBuilds.Length)
                {
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона транзакций");
                }
                return ArrayBuilds[index];
            }
            set
            {
                // Проверка выхода за границы массива
                if (index < 0 || index >= ArrayBuilds.Length)
                {
                    throw new IndexOutOfRangeException(
                        $"Индекс {index} вне диапазона [0, {ArrayBuilds.Length - 1}]");
                }

                // Проверка, что значение не null
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), "Здание не может быть null");
                }

                ArrayBuilds[index] = value;
            }
        }

        public bool AddBuilding(Building building)
        {
            if (building == null)
                throw new ArgumentNullException(nameof(building));

            for (int i = 0; i < ArrayBuilds.Length; i++)
            {
                if (ArrayBuilds[i] == null)
                {
                    ArrayBuilds[i] = building;
                    return true;
                }
            }
            return false; // Нет свободных мест
        }

        public void DisplayAllBuildings()
        {
            Console.WriteLine($"Всего мест в коллекции: {ArrayBuilds.Length}");
            Console.WriteLine("-----------------------------------");

            for (int i = 0; i < ArrayBuilds.Length; i++)
            {
                if (ArrayBuilds[i] != null)
                {
                    Console.WriteLine($"[{i}] {ArrayBuilds[i]}");
                }
                else
                {
                    Console.WriteLine($"[{i}] <Пусто>");
                }
            }
            Console.WriteLine("-----------------------------------");
        }
    }
}

