using System;

namespace PersonHierarchy
{
    // Базовий клас
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Віртуальні методи
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Ім'я: {Name}, Вік: {Age}");
        }

        public virtual void ShowRole()
        {
            Console.WriteLine("Роль: Персона");
        }
    }

    // Похідний клас Робітник
    class Worker : Person
    {
        public Worker(string name, int age) : base(name, age) { }

        public override void ShowInfo()
        {
            Console.WriteLine($"Робітник: {Name}, Вік: {Age}");
        }

        public override void ShowRole()
        {
            Console.WriteLine("Роль: Робітник");
        }

        // Метод 1: посада і зарплата
        public void SetPositionAndSalary(string position, double salary)
        {
            Console.WriteLine($"Посада: {position}, Зарплата: {salary} грн");
        }

        // Метод 2: середня зарплата за 6 місяців
        public double AverageSalary()
        {
            double[] salaries = { 12000, 12500, 13000, 12800, 13500, 14000 };
            double sum = 0;
            foreach (double s in salaries)
                sum += s;
            return sum / salaries.Length;
        }
    }

    // Похідний клас Інженер
    class Engineer : Person
    {
        public double Salary { get; set; }
        public int Experience { get; set; }

        public Engineer(string name, int age, double salary, int experience)
            : base(name, age)
        {
            Salary = salary;
            Experience = experience;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Інженер: {Name}, Вік: {Age}, Зарплата: {Salary}, Стаж: {Experience} років");
        }

        public override void ShowRole()
        {
            Console.WriteLine("Роль: Інженер");
        }

        public void ShowDetails()
        {
            Console.WriteLine($"Ім'я: {Name}, Вік: {Age}, Посада: Інженер, Зарплата: {Salary}, Стаж: {Experience} років");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Робітник
            Worker worker = new Worker("Петро", 35);
            worker.ShowInfo();
            worker.ShowRole();
            worker.SetPositionAndSalary("Слюсар", 15000);
            double avgSalary = worker.AverageSalary();
            Console.WriteLine($"Середня зарплата за 6 місяців: {avgSalary} грн");

            Console.WriteLine();

            // Інженер
            Engineer engineer = new Engineer("Іван", 40, 25000, 10);
            engineer.ShowInfo();
            engineer.ShowRole();
            engineer.ShowDetails();

            Console.ReadLine();
        }
    }
}
