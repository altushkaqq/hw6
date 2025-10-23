namespace ClassTumakov
{
    public class Building
    {
        private int _id;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;
        private static int _lastBuildingId = 0;
        public Building()
        {
            _id = GenerateBuildingId();
        }
        public Building(double height, int floors, int apartments, int entrances)
        {
            _id = GenerateBuildingId();
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }
        public int GetId()
        {
            return _id;
        }
        public double GetHeight()
        {
            return _height;
        }
        public int GetFloors()
        {
            return _floors;
        }
        public int GetApartments()
        {
            return _apartments;
        }
        public int GetEntrances()
        {
            return _entrances;
        }
        public void SetHeight(double height)
        {
            if (height > 0)
            {
                _height = height;
            }
            else
            {
                throw new ArgumentException("Высота должна быть положительным числом");
            }
        }
        public void SetFloors(int floors)
        {
            if (floors > 0)
            {
                _floors = floors;
            }
            else
            {
                throw new ArgumentException("Количество этажей должно быть положительным числом");
            }
        }
        public void SetApartments(int apartments)
        {
            if (apartments > 0)
            {
                _apartments = apartments;
            }
            else
            {
                throw new ArgumentException("Количество квартир должно быть положительным числом");
            }
        }
        public void SetEntrances(int entrances)
        {
            if (entrances > 0)
            {
                _entrances = entrances;
            }
            else
            {
                throw new ArgumentException("Количество подъездов должно быть положительным числом");
            }
        }
        private static int GenerateBuildingId()
        {
            _lastBuildingId++;
            return _lastBuildingId;
        }
        public static int GetLastBuildingId()
        {
            return _lastBuildingId;
        }
        public double CalculateFloorHeight()
        {
            return _height / _floors;
        }
        public int CalculateApartmentsPerEntrance()
        {
            return _apartments / _entrances;
        }
        public int CalculateApartmentsPerFloor()
        {
            return _apartments / _floors;
        }
        public int CalculateApartmentsPerFloorPerEntrance()
        {
            return _apartments / (_floors * _entrances);
        }
        public int CalculateFloorsPerEntrance()
        {
            return _floors / _entrances;
        }
        public void PrintBuildingInfo()
        {
            Console.WriteLine($"Информация о здании {_id}");
            Console.WriteLine($"Высота: {_height} м");
            Console.WriteLine($"Количество этажей: {_floors}");
            Console.WriteLine($"Количество квартир: {_apartments}");
            Console.WriteLine($"Количество подъездов: {_entrances}");
            try
            {
                Console.WriteLine($"Высота этажа: {CalculateFloorHeight()} м");
                Console.WriteLine($"Квартир в подъезде: {CalculateApartmentsPerEntrance()}");
                Console.WriteLine($"Квартир на этаже: {CalculateApartmentsPerFloor()}");
                Console.WriteLine($"Квартир на этаже в подъезде: {CalculateApartmentsPerFloorPerEntrance()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при вычислениях: {ex.Message}");
            }
        }
    }
}
