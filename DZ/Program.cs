
namespace SalaryCalculationApp
{
    public class Employee
    {
        public string Name { get; set; }
        public decimal BaseSalary { get; set; }

        public Employee(string name, decimal baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public virtual decimal CalculateMonthlySalary()
        {
            return BaseSalary;
        }

        public virtual string RoleName => "Сотрудник";
    }

    public class Manager : Employee
    {
        public decimal Bonus { get; set; }

        public Manager(string name, decimal baseSalary, decimal bonus)
            : base(name, baseSalary)
        {
            Bonus = bonus;
        }

        public override string RoleName => "Менеджер";

        public override decimal CalculateMonthlySalary()
        {
            return BaseSalary + Bonus;
        }
    }

    public class Developer : Employee
    {
        public int LinesOfCodeWritten { get; set; }

        private const decimal RatePerLine = 1.5m;

        public Developer(string name, decimal baseSalary, int linesOfCodeWritten)
            : base(name, baseSalary)
        {
            LinesOfCodeWritten = linesOfCodeWritten;
        }

        public override string RoleName => "Разработчик";

        public override decimal CalculateMonthlySalary()
        {
            decimal codeBonus = LinesOfCodeWritten * RatePerLine;
            return BaseSalary + codeBonus;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Manager("Иван Петров", 80000m, 25000m),
                
                new Developer("Анна Сидорова", 90000m, 3500),
                
                new Manager("Олег Васильев", 100000m, 30000m)
            };

            Console.WriteLine("--- Расчет заработной платы ---");

            foreach (Employee emp in employees)
            {
                Console.WriteLine($"Зарплата для {emp.RoleName} {emp.Name}: {emp.CalculateMonthlySalary()}");
            }

            Console.ReadKey();
        }
    }
}
