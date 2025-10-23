namespace hw6fail
{
    // Абстрактный класс, определяет интерфейс для всех участников лагеря
    public abstract class CampParticipant
    {
        // Свойства только на чтение
        public int _id { get; }
        public string _name { get; }

        // Свойства на чтение-запись
        public int _age { get; set; }
        public string _group { get; set; }
        public bool _isActive { get; set; }
        public DateTime _registrationDate { get; set; }
        public static int TotalParticipants { get; private set; }
        // Конструктор
        protected CampParticipant(int id, string name, int age, string group)
        {
            _id = id;
            _name = name;
            _age = age;
            _group = group;
            _isActive = true;
            _registrationDate = DateTime.Now;
            TotalParticipants++;
        }
        // Абстрактные методы
        public abstract void DisplayInfo();
        public abstract string GetRole();
        // Виртуальные методы
        public virtual void ParticipateInActivity()
        {
            Console.WriteLine($"{_name} участвует в общей активности");
        }
        public virtual string GetSchedule()
        {
            return "Общее расписание: завтрак, активности, обед, отдых, ужин";
        }
        // Обычные методы
        public void MarkAsInactive()
        {
            _isActive = false;
            Console.WriteLine($"{_name} отмечен как неактивный участник");
        }
        public int GetDaysInCamp()
        {
            return (DateTime.Now - _registrationDate).Days;
        }
    }
    // Класс-наследник 1: Вожатый
    public class Counselor : CampParticipant
    {
        public string _specialization { get; set; }
        public int _yearsOfExperience { get; set; }
        public List<string> _responsibilities { get; set; }
        // Конструктор 1
        public Counselor(int id, string name, int age, string group, string specialization)
            : base(id, name, age, group)
        {
            _specialization = specialization;
            _yearsOfExperience = 0;
            _responsibilities = new List<string>();
        }
        // Конструктор 2
        public Counselor(int id, string name, int age, string group, string specialization,
                        int experience) : base(id, name, age, group)
        {
            _specialization = specialization;
            _yearsOfExperience = experience;
            _responsibilities = new List<string>();
        }
        // Реализация абстрактных методов
        public override void DisplayInfo()
        {
            Console.WriteLine($"Вожатый");
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Имя: {_name}");
            Console.WriteLine($"Возраст: {_age}");
            Console.WriteLine($"Отряд: {_group}");
            Console.WriteLine($"Специализация: {_specialization}");
            Console.WriteLine($"Опыт работы: {_yearsOfExperience} года");
            Console.WriteLine($"Статус: {(_isActive ? "Активен" : "Неактивен")}");
        }
        public override string GetRole()
        {
            return "Вожатый";
        }
        // Переопределение виртуального метода
        public override void ParticipateInActivity()
        {
            Console.WriteLine($"{_name} организует и руководит активностью для детей");
        }
        public void ConductMeeting()
        {
            Console.WriteLine($"{_name} проводит свечку с детьми отряда {_group}");
        }
        public void DisplayResponsibilities()
        {
            Console.WriteLine($"Обязанности {_name}:");
            foreach (var responsibility in _responsibilities)
            {
                Console.WriteLine(responsibility);
            }
        }
    }
    // Класс-наследник 2: Ребенок
    public class Child : CampParticipant
    {
        public string _parentName { get; set; }
        public string _parentPhone { get; set; }
        public List<string> _allergies { get; set; }
        public List<string> _achievements { get; set; }
        public int _points { get; set; }
        // Конструктор 1
        public Child(int id, string name, int age, string group, string parentName, string parentPhone)
            : base(id, name, age, group)
        {
            _parentName = parentName;
            _parentPhone = parentPhone;
            _allergies = new List<string>();
            _achievements = new List<string>();
            _points = 0;
        }
        // Конструктор 2
        public Child(int id, string name, int age, string group, string parentName,
                    string parentPhone, List<string> allergies) : base(id, name, age, group)
        {
            _parentName = parentName;
            _parentPhone = parentPhone;
            if (allergies != null)
            {
                _allergies = allergies;
            }
            else
            {
                _allergies = new List<string>();
            }
            _achievements = new List<string>();
            _points = 0;
        }
        // Реализация абстрактных методов
        public override void DisplayInfo()
        {
            Console.WriteLine($"Ребёнок");
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Имя: {_name}");
            Console.WriteLine($"Возраст: {_age}");
            Console.WriteLine($"Отряд: {_group}");
            Console.WriteLine($"Родитель: {_parentName}");
            Console.WriteLine($"Телефон родителя: {_parentPhone}");
            Console.WriteLine($"Аллергии: {(_allergies.Count > 0 ? string.Join(", ", _allergies) : "нет")}");
            Console.WriteLine($"Баллы: {_points}");
            Console.WriteLine($"Статус: {(_isActive ? "Активен" : "Неактивен")}");
        }
        public override string GetRole()
        {
            return "Участник";
        }
        // Переопределение виртуального метода
        public override void ParticipateInActivity()
        {
            Console.WriteLine($"{_name} активно участвует в мероприятиях");
        }
        public override string GetSchedule()
        {
            return $"Расписание дня для {_name}: 8:00 подъем, 9:00 завтрак, 10:00 кружки, 13:00 обед, 15:00 игры, 18:00 ужин, 21:00 отбой";
        }
        public void AddAllergy(string allergy)
        {
            if (!_allergies.Contains(allergy))
            {
                _allergies.Add(allergy);
                Console.WriteLine($"Добавлена аллергия: {allergy}");
            }
        }
        public void AddAchievement(string achievement)
        {
            _achievements.Add(achievement);
            _points += 10;
            Console.WriteLine($"Добавлено достижение: {achievement}. Текущие баллы: {_points}");
        }
        public void DisplayAchievements()
        {
            Console.WriteLine($"Достижения {_name}:");
            if (_achievements.Count > 0)
            {
                foreach (var achievement in _achievements)
                {
                    Console.WriteLine(achievement);
                }
            }
            else
            {
                Console.WriteLine("Пока нет достижений");
            }
        }
        public void RedeemPoints()
        {
            if (_points >= 50)
            {
                Console.WriteLine($"{_name} может обменять {_points} баллов/a на приз!");
                _points = 0;
            }
            else
            {
                Console.WriteLine($"Недостаточно баллов для обмена. Нужно 50, сейчас {_points}");
            }
        }
    }
    // Дополнительный класс: Лагерная смена
    public class CampSession
    {
        public string _name { get; set; }
        public DateTime _startDate { get; set; }
        public DateTime _endDate { get; set; }
        public int _maxParticipants { get; set; }
        public List<CampParticipant> _participants { get; set; }
        // Конструктор
        public CampSession(string name, DateTime startDate, DateTime endDate, int maxParticipants)
        {
            _name = name;
            _startDate = startDate;
            _endDate = endDate;
            _maxParticipants = maxParticipants;
            _participants = new List<CampParticipant>();
        }

        // Методы
        public void AddParticipant(CampParticipant participant)
        {
            if (_participants.Count < _maxParticipants)
            {
                _participants.Add(participant);
                Console.WriteLine($"{participant._name} добавлен в смену '{_name}'");
            }
            else
            {
                Console.WriteLine($"Нельзя добавить {participant._name}. Достигнут лимит участников!");
            }
        }
        public void DisplaySessionInfo()
        {
            Console.WriteLine($"Смена: {_name}");
            Console.WriteLine($"Период: {_startDate:dd.MM.yyyy} - {_endDate:dd.MM.yyyy}");
            Console.WriteLine($"Участников: {_participants.Count}/{_maxParticipants}");
            var counselors = _participants.OfType<Counselor>();
            var children = _participants.OfType<Child>();
            Console.WriteLine($"Вожатых: {counselors.Count()}");
            Console.WriteLine($"Детей: {children.Count()}");
        }
        public void ConductDailyActivities()
        {
            Console.WriteLine($"\n--- Ежедневные активности смены '{_name}' ---");
            foreach (var participant in _participants)
            {
                participant.ParticipateInActivity();
            }
        }
        public void DisplayAllParticipants()
        {
            Console.WriteLine($"\n--- Все участники смены '{_name}' ---");
            foreach (var participant in _participants)
            {
                participant.DisplayInfo();
                Console.WriteLine();
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа летнего лагеря Совёнок");
            var summerSession = new CampSession("Путь к звёздам",
                new DateTime(2010, 7, 1), new DateTime(2010, 7, 21), 50);
            var counselor1 = new Counselor(1, "Ольга Дмитриевна", 35, "Старшая", "Спорт", 8);
            var counselor2 = new Counselor(2, "Лена", 28, "Младшая", "Творчество", 3);
            var child1 = new Child(101, "Семён Королев", 12, "Старшая", "Ольга Королева", "+79111234567");
            var child2 = new Child(102, "Иван Козлов", 10, "Младшая", "Мария Козлова", "+79122345678");
            var child3 = new Child(103, "София Васнецова", 11, "Старшая", "Анна Васнецова", "+79133456789",
                new List<string> { "апельсины", "шоколад" });
            summerSession.AddParticipant(counselor1);
            summerSession.AddParticipant(counselor2);
            summerSession.AddParticipant(child1);
            summerSession.AddParticipant(child2);
            summerSession.AddParticipant(child3);
            summerSession.DisplaySessionInfo();
            child1.AddAllergy("пыльца");
            child1.AddAchievement("Победитель в конкурсе рисунков");
            child1.AddAchievement("Лучший игрок в футбол");
            child2.AddAchievement("Самая оригинальная поделка");
            child3.AddAchievement("Лучший рассказчик");
            List<CampParticipant> allParticipants = new List<CampParticipant> { counselor1, counselor2, child1, child2, child3 };
            foreach (var participant in allParticipants)
            {
                Console.WriteLine($"\nРоль: {participant.GetRole()}");
                participant.ParticipateInActivity();
                Console.WriteLine($"Расписание: {participant.GetSchedule()}");
            }
            counselor1.DisplayInfo();
            counselor1.DisplayResponsibilities();
            Console.WriteLine();
            child1.DisplayInfo();
            child1.DisplayAchievements();
            Console.WriteLine("Система баллов");
            child1.RedeemPoints();
            child1.AddAchievement("Участник экологической акции");
            child1.AddAchievement("Помощник воспитателя");
            child1.AddAchievement("Лучший дежурный");
            child1.AddAchievement("Победитель викторины");
            child1.RedeemPoints();
            summerSession.ConductDailyActivities();
            Console.WriteLine($"Всего участников в лагере: {CampParticipant.TotalParticipants}");
            Console.WriteLine($"Всего участников в текущей смене: {summerSession._participants.Count}");
            child2.MarkAsInactive();
            summerSession.DisplayAllParticipants();
        }
    }
}