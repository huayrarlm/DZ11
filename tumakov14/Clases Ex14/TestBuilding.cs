namespace tumakov14
{
    // Тестовый класс с другим атрибутом для сравнения
    [DeveloperInfo("Екатерина Шишкина", "ООО 'ШтрихКод'", "1.5")]
    public class TestBuilding : Building
    {
        // Дополнительное свойство для тестового класса
        public string BuildingType { get; set; }

        public TestBuilding(double height, int floors, int apartments, int entrances, string type) : base(height, floors, apartments, entrances)
        {
            BuildingType = type;
        }
    }
}