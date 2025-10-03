using System;
using System.Collections.Generic;

namespace EmployeeAccountingSystem{
    public abstract class Employee
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public string Position { get; set; }

        public Employee(string name, int id, string position)
        {
            Name = name;
            Id = id;
            Position = position;
        }

        public abstract decimal CalculateSalary();
    }
// Worker
    public class Worker : Employee
    {
        public decimal HourlyRate { get; set; }
        public int HoursWorked { get; set; }

        public Worker(string name, int id, string position, decimal hourlyRate, int hoursWorked)
            : base(name, id, position)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
// Manager
    public class Manager : Employee
    {
        public decimal FixedSalary { get; set; }
        public decimal Bonus { get; set; }

        public Manager(string name, int id, string position, decimal fixedSalary, decimal bonus)
            : base(name, id, position)
        {
            FixedSalary = fixedSalary;
            Bonus = bonus;
        }

        public override decimal CalculateSalary()
        {
            return FixedSalary + Bonus;
        }
    }
// Main
    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            employees.Add(new Worker("Али", 1, "Слесарь", 500m, 160));
            employees.Add(new Worker("Чел", 2, "Токарь", 400m, 150));
            employees.Add(new Manager("Дарын", 3, "Менеджер отдела", 30000m, 5000m));
            employees.Add(new Manager("Сергей", 4, "Руководитель", 40000m, 10000m));

            foreach (var emp in employees)
            {
                Console.WriteLine($"Сотрудник: {emp.Name}, Должность: {emp.Position}, Зарплата: {emp.CalculateSalary()} тг.");
            }
            Console.ReadLine();
        }
    }
}
