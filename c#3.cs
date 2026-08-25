using System;
using System.Collections.Generic;
using System.Linq;

namespace AdvancedCharp
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Salary { get; set; }
    }
    public class GenericListManager<T>
    {
        private readonly List<T> items = new List<T>();
        private readonly List<string> logs = new List<string>();

        public void Add(T item) { items.Add(item); logs.Add($"[{DateTime.Now}] Added: {item}"); }
        public void Edit(T item) { logs.Add($"[{DateTime.Now}] Updated: {item}"); }
        public void Delete(T item) { items.Remove(item); logs.Add($"[{DateTime.Now}] Deleted: {item}"); }
        public T Find(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
        public IEnumerable<T> Where(Func<T, bool> predicate) => items.Where(predicate);
        public List<string> GetLogs() => logs;
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var employeeManager = new GenericListManager<Employee>();
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("========== Employee Menu ==========");
                Console.WriteLine("1) Add employee\n2) Update employee name by id\n3) Delete employee by id\n4) Search in employees\n5) Render logs\n0) Exit");
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int option)) continue;

                switch (option)
               {
    case 1:
        Console.Write("Enter ID: ");
        int id;
        int.TryParse(Console.ReadLine(), out id);

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Salary: ");
        decimal salary;
        decimal.TryParse(Console.ReadLine(), out salary);
        Employee newEmp = new Employee();
        newEmp.Id = id;
        newEmp.Name = name;
        newEmp.Salary = salary;
        employeeManager.Add(newEmp);
    
        Console.WriteLine("Employee Added!");
        break;

    case 2:
        Console.Write("Enter Employee ID to update: ");
        int uId;
        int.TryParse(Console.ReadLine(), out uId);

        var emp = employeeManager.Find(e => e.Id == uId);
        if (emp != null)
        {
            Console.Write("Enter New Name: ");
            emp.Name = Console.ReadLine();
            employeeManager.Edit(emp);
            Console.WriteLine("Updated!");
        }
        else
        {
            Console.WriteLine("Not found");
        }
        break;

    case 3:
        Console.Write("Enter Employee ID to delete: ");
        int dId;
        int.TryParse(Console.ReadLine(), out dId);

        var empDel = employeeManager.Find(e => e.Id == dId);
        if (empDel != null)
        {
            employeeManager.Delete(empDel);
            Console.WriteLine("Deleted!");
        }
        else
        {
            Console.WriteLine("Not found");
        }
        break;

    case 4:
        Console.Write("Enter search text: ");
        string searchText = Console.ReadLine();
        var results = employeeManager.Where(e => e.Name.ToLower().Contains(searchText.ToLower()));
        foreach (var e in results)
        {
            Console.WriteLine("ID: " + e.Id + ", Name: " + e.Name + ", Salary: " + e.Salary);
        }
        break;

    case 5:
        var logs = employeeManager.GetLogs();
        foreach (var log in logs)
        {
            Console.WriteLine(log);
        }
        break;

    case 0:
        isRunning = false;
        break;
}
                }
            }
        }
    }