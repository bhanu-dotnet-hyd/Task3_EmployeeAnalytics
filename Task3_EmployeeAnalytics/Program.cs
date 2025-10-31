using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3_EmployeeAnalytics;

namespace Task3_EmployeeAnalytics
{
    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 48000, Experience = 3 },
                new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 75000, Experience = 5 },
                new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 62000, Experience = 4 },
                new Employee { Id = 4, Name = "Diana", Department = "IT", Salary = 88000, Experience = 7 },
                new Employee { Id = 5, Name = "Ethan", Department = "HR", Salary = 51000, Experience = 2 },
                new Employee { Id = 6, Name = "Fiona", Department = "Marketing", Salary = 47000, Experience = 1 },
                new Employee { Id = 7, Name = "George", Department = "Finance", Salary = 54000, Experience = 6 },
                new Employee { Id = 8, Name = "Hannah", Department = "Marketing", Salary = 68000, Experience = 4 },
                new Employee { Id = 9, Name = "Ian", Department = "IT", Salary = 49000, Experience = 3 },
                new Employee { Id = 10, Name = "Julia", Department = "HR", Salary = 53000, Experience = 5 }
            };

            Console.WriteLine("\n--- Employees with Salary > 50,000 ---");
            var highEarners = employees.Where(e => e.Salary > 50000);
            foreach (var e in highEarners)
                Console.WriteLine($"{e.Name} - {e.Department} - Rs. {e.Salary}");

            Console.WriteLine("\n--- Employees Sorted by Experience (Descending) ---");
            var sortedByExperience = employees.OrderByDescending(e => e.Experience);
            foreach (var e in sortedByExperience)
                Console.WriteLine($"{e.Name} - {e.Experience} years");

            Console.WriteLine("\n--- Employees Grouped by Department ---");
            var groupedByDept = employees.GroupBy(e => e.Department);
            foreach (var group in groupedByDept)
                Console.WriteLine($"{group.Key}: {group.Count()} employees");

            Console.WriteLine("\n--- Salary Analytics ---");
            var maxSalary = employees.Max(e => e.Salary);
            var minSalary = employees.Min(e => e.Salary);
            var avgSalary = employees.Average(e => e.Salary);
            Console.WriteLine($"Highest Salary: Rs. {maxSalary}");
            Console.WriteLine($"Lowest Salary: Rs. {minSalary}");
            Console.WriteLine($"Average Salary: Rs. {avgSalary:F2}");

            Console.WriteLine("\n--- Name and Department Projection ---");
            var nameDeptProjection = employees.Select(e => new { e.Name, e.Department });
            foreach (var e in nameDeptProjection)
                Console.WriteLine($"{e.Name} - {e.Department}");
        }
    }
}
