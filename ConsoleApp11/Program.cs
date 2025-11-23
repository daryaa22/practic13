using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace P13
{
    class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }

        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade >= 0 && grade <= 100 ? grade : 0;
        }

        public void ShowInfo() => Console.WriteLine($"{Name}: {Grade}");
    }

    class BankAccount
    {
        public decimal Balance { get; private set; }
        public string AccountNumber { get; }

        public BankAccount(string number, decimal balance = 0)
        {
            AccountNumber = number;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0) Balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }

    class Car
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public Car(string model = "Unknown", int speed = 0)
        {
            Model = model;
            Speed = speed >= 0 ? speed : 0;
        }

        public void Drive() => Console.WriteLine($"{Model} едет со скоростью {Speed} км/ч.");
        public void Stop()
        {
            Speed = 0;
            Console.WriteLine($"{Model} остановилась.");
        }
    }

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void Introduce() => Console.WriteLine($"Я {Name}, мне {Age} лет.");
    }

    class Student2 : Person
    {
        public int Grade { get; set; }

        public Student2(string name, int age, int grade) : base(name, age)
        {
            Grade = grade;
        }

        public void Study() => Console.WriteLine($"{Name} учится, оценка: {Grade}.");
    }

    class Dog
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Dog(string name, int age)
        {
            Name = name;
            Age = age >= 0 && age <= 20 ? age : 0;
        }

        public void Bark() => Console.WriteLine($"{Name} говорит: Гав-гав!");
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Student
            var student = new Student("Егор", 85);
            student.ShowInfo();

            // BankAccount
            var account = new BankAccount("123456789", 1000);
            account.Deposit(500);
            account.Withdraw(200);

            // Car
            var car1 = new Car("Toyota", 100);
            var car2 = new Car("Ford");
            car1.Drive();
            car2.Drive();

            // Inheritance
            var student2 = new Student2("Даша", 17, 85);
            student2.Introduce();
            student2.Study();

            // Dog
            var dog = new Dog("Марсик)", 5);
            dog.Bark();

            Console.ReadLine();
        }
    }
}