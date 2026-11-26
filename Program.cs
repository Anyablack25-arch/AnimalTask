using System;

namespace AnimalsTask
{
    // === Базовый класс для Заданий 1–4 ===
    class Animal
    {
        public string Name { get; set; }

        // Конструктор по умолчанию (для Заданий 1–3)
        public Animal() { }

        // Задание 4: конструктор с параметром
        public Animal(string name)
        {
            Name = name;
            Console.WriteLine($"Создано животное: {Name}");
        }

        // Задание 1
        public void Eat()
        {
            Console.WriteLine("Животное ест.");
        }

        // Задание 2
        public virtual void Speak()
        {
            Console.WriteLine("Животное издаёт звук");
        }

        // Задание 3
        public virtual void Move()
        {
            Console.WriteLine("Животное двигается.");
        }
    }

    // === Дочерний класс Dog ===
    class Dog : Animal
    {
        // Задание 1
        public void Bark()
        {
            Console.WriteLine("Собака лает.");
        }

        // Задание 2
        public override void Speak()
        {
            Console.WriteLine("Собака говорит: Гав-гав!");
        }

        // Задание 3
        public override void Move()
        {
            base.Move();
            Console.WriteLine("Собака бежит по дороге.");
        }
    }

    // === Дочерний класс Cat ===
    class Cat : Animal
    {
        // Конструктор по умолчанию (для Заданий 1–3)
        public Cat() { }

        // Задание 4: конструктор с вызовом base(name)
        public Cat(string name) : base(name)
        {
            Console.WriteLine($"Создана кошка по имени {Name}");
        }

        // Задание 1
        public void Meow()
        {
            Console.WriteLine("Кошка мяукает.");
        }

        // Задание 2
        public override void Speak()
        {
            Console.WriteLine("Кошка говорит: Мяу!");
        }
    }

    // === Классы для Задания 5 (Многоуровневое наследование) ===
    class Transport
    {
        public virtual void Drive()
        {
            Console.WriteLine("Транспорт движется");
        }
    }

    class Car : Transport
    {
        public override void Drive()
        {
            Console.WriteLine("Машина едет по дороге");
        }
    }

    class ElectricCar : Car
    {
        public override void Drive()
        {
            Console.WriteLine("Электромобиль тихо едет на батарее.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // === ЗАДАНИЕ 1 ===
            Console.WriteLine("--- Задание 1 ---");
            Dog dog = new Dog { Name = "Рекс" };
            Cat cat = new Cat { Name = "Барсик" };

            Console.WriteLine($"Собака {dog.Name}:");
            dog.Eat();
            dog.Bark();

            Console.WriteLine($"Кошка {cat.Name}:");
            cat.Eat();
            cat.Meow();

            Console.WriteLine();

            // === ЗАДАНИЕ 2 ===
            Console.WriteLine("--- Задание 2 ---");
            dog.Speak();
            cat.Speak();

            Console.WriteLine();

            // === ЗАДАНИЕ 3 ===
            Console.WriteLine("--- Задание 3 ---");
            dog.Move();

            Console.WriteLine();

            // === ЗАДАНИЕ 4 ===
            Console.WriteLine("--- Задание 4 ---");
            Cat namedCat = new Cat("Мурка");

            Console.WriteLine();

            // === ЗАДАНИЕ 5 ===
            Console.WriteLine("--- Задание 5 ---");
            Transport transport = new Transport();
            Car car = new Car();
            ElectricCar electricCar = new ElectricCar();

            transport.Drive();
            car.Drive();
            electricCar.Drive();
        }
    }
}