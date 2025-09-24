using System;
using System.Collections.Generic;

abstract class Employee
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

    public abstract double CalculateSalary();

    public virtual void ShowInfo()
    {
        Console.WriteLine($"ID: {Id}, Имя: {Name}, Должность: {Position}, Зарплата: {CalculateSalary()}");
    }
}

class Worker : Employee
{
    public double HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public Worker(string name, int id, double hourlyRate, int hoursWorked)
        : base(name, id, "Рабочий")
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    public override double CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}

class Manager : Employee
{
    public double FixedSalary { get; set; }
    public double Bonus { get; set; }

    public Manager(string name, int id, double fixedSalary, double bonus)
        : base(name, id, "Менеджер")
    {
        FixedSalary = fixedSalary;
        Bonus = bonus;
    }

    public override double CalculateSalary()
    {
        return FixedSalary + Bonus;
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>();
        int nextId = 1;
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Система учета сотрудников ---");
            Console.WriteLine("1. Добавить рабочего");
            Console.WriteLine("2. Добавить менеджера");
            Console.WriteLine("3. Показать всех сотрудников");
            Console.WriteLine("4. Выход");
            Console.WriteLine("5. Расчёт зарплаты по ID");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    try
                    {
                        Console.Write("Введите имя рабочего: ");
                        string name = Console.ReadLine();

                        Console.Write("Введите ставку за час: ");
                        if (!double.TryParse(Console.ReadLine(), out double rate))
                            throw new Exception("Ставка должна быть числом!");

                        Console.Write("Введите количество отработанных часов: ");
                        if (!int.TryParse(Console.ReadLine(), out int hours))
                            throw new Exception("Количество часов должно быть целым числом!");

                        Worker worker = new Worker(name, nextId++, rate, hours);
                        employees.Add(worker);
                        Console.WriteLine($"Рабочий успешно добавлен! Его ID: {worker.Id}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;

                case "2":
                    try
                    {
                        Console.Write("Введите имя менеджера: ");
                        string name = Console.ReadLine();

                        Console.Write("Введите фиксированную зарплату: ");
                        if (!double.TryParse(Console.ReadLine(), out double salary))
                            throw new Exception("Зарплата должна быть числом!");

                        Console.Write("Введите премию: ");
                        if (!double.TryParse(Console.ReadLine(), out double bonus))
                            throw new Exception("Премия должна быть числом!");

                        Manager manager = new Manager(name, nextId++, salary, bonus);
                        employees.Add(manager);
                        Console.WriteLine($"Менеджер успешно добавлен! Его ID: {manager.Id}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;

                case "3":
                    try
                    {
                        if (employees.Count == 0)
                        {
                            Console.WriteLine("Список сотрудников пуст.");
                        }
                        else
                        {
                            Console.WriteLine("\n--- Сотрудники ---");
                            foreach (var emp in employees)
                            {
                                emp.ShowInfo();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при выводе сотрудников: {ex.Message}");
                    }
                    break;

                case "4":
                    running = false;
                    Console.WriteLine("Выход из программы...");
                    break;

                case "5":
                    try
                    {
                        if (employees.Count == 0)
                        {
                            Console.WriteLine("Список сотрудников пуст.");
                            break;
                        }

                        Console.Write("Введите ID сотрудника: ");
                        if (!int.TryParse(Console.ReadLine(), out int searchId))
                            throw new Exception("ID должен быть числом!");

                        Employee found = employees.Find(e => e.Id == searchId);

                        if (found != null)
                        {
                            Console.WriteLine($"Зарплата сотрудника {found.Name} ({found.Position}) = {found.CalculateSalary()}");
                        }
                        else
                        {
                            Console.WriteLine("Сотрудник с таким ID не найден!");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;

                default:
                    Console.WriteLine("Неверный выбор, попробуйте снова!");
                    break;
            }
        }
    }
}