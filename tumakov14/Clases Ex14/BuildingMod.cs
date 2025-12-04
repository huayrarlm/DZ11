using System;

namespace tumakov14
{
    // Применяем пользовательский атрибут к классу Building
    [DeveloperInfo("Рамзес", "ООО РосТех", "1.0")]
    public class Building
    {
        private static int _lastBuildingNumber = 0;

        private int _buildingNumber;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public static int PropertiesLastBuildingNumber
        {
            get { return _lastBuildingNumber; }
        }
        public  int PropertiesBuildingNumber
        {
            get { return _buildingNumber; }
        }
        public double PropertiesHeight
        {
            get { return  _height; }
            set
            {
                if (value < 0) throw new ArgumentException("Высота не может быть отрицательной");
                _height = value;
            }
        }
        public int PropertiesFloors
        {
            get { return  _floors; }
            set
            {
                if (value < 0) throw new ArgumentException("Этажей должно быть больше 0");
                _floors = value;
            }
        }
        public int PropertiesApartnebts
        {
            get { return  _apartments; }
            set
            {
                if (value < 0) throw new ArgumentException("Квартир не может быть отрицательное количество");
                _apartments = value;
            }
        }
        public int PropertiesEntrances
        {
            get { return  _entrances; }
            set
            {
                if (value < 0) throw new ArgumentException("Подъездов должно быть больше 0");
                _entrances = value;
            }
        }


        internal Building(double height, int floors, int apartments, int entrances)
        {
            _buildingNumber = GenerateBuildingNumber();
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        internal Building(int buildingNumber, double height, int floors, int apartments, int entrances)
        {
            _buildingNumber = buildingNumber;
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        public double FloorHeight()
        {
            return _floors > 0 ? Math.Round(_height / _floors, 2) : 0;
        }

        public int ApartmentsPerEntrance()
        {
            return _entrances > 0 ? _apartments / _entrances : 0;
        }

        public int ApartmentsPerFloor()
        {
            return (_entrances > 0 && _floors > 0) ? _apartments / (_entrances * _floors) : 0;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Здание {_buildingNumber}");
            Console.WriteLine($"Высота: {_height} м, Этажей: {_floors}");
            Console.WriteLine($"Квартир: {_apartments}, Подъездов: {_entrances}");
            Console.WriteLine($"Высота этажа: {FloorHeight()} м");
            Console.WriteLine($"Квартир в подъезде: {ApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {ApartmentsPerFloor()}");
        }
        private static int GenerateBuildingNumber()
        {
            _lastBuildingNumber++;
            return _lastBuildingNumber;
        }
        public override string ToString()
        {
            return $"Здание: Высота={_height}м, " +
                   $"Квартир={_apartments}, Этажей={_floors}, Подъездов={_entrances}"+
                   $"Высота этажа={FloorHeight()}, Квартир в подъезде={ApartmentsPerEntrance()}, Квартир на этаже={ApartmentsPerFloor()}";
        }
    }
}