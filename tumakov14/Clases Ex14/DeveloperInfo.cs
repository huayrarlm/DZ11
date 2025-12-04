using System;

namespace tumakov14
{
    // Пользовательский атрибут для хранения информации о разработчике
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class DeveloperInfoAttribute : Attribute
    {
        // Поля для хранения информации
        private string developerName;
        private string organization;
        private DateTime creationDate;
        private string version;

        // Конструктор с обязательными параметрами
        public DeveloperInfoAttribute(string developer, string organization)
        {
            this.developerName = developer;
            this.organization = organization;
            this.creationDate = DateTime.Now;
            this.version = "1.0";
        }

        // Конструктор с дополнительными параметрами
        public DeveloperInfoAttribute(string developer, string organization, string version)
        {
            this.developerName = developer;
            this.organization = organization;
            this.creationDate = DateTime.Now;
            this.version = version;
        }

        // Свойства только для чтения
        public string DeveloperName
        {
            get { return developerName; }
        }

        public string Organization
        {
            get { return organization; }
        }

        public DateTime CreationDate
        {
            get { return creationDate; }
        }

        public string Version
        {
            get { return version; }
        }

        public object DevelopmentDate { get; internal set; }

        // Метод для вывода информации
        public void PrintInfo()
        {
            Console.WriteLine("=== ИНФОРМАЦИЯ О РАЗРАБОТЧИКЕ ===");
            Console.WriteLine($"Разработчик: {developerName}");
            Console.WriteLine($"Организация: {organization}");
            Console.WriteLine($"Дата создания: {creationDate:dd.MM.yyyy}");
            Console.WriteLine($"Версия: {version}");
            Console.WriteLine("=================================");
        }
    }
}