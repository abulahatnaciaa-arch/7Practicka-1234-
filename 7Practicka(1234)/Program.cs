using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _30._03
{
    internal class Program
    {
        //1 задание

        //static void Main(string[] args)
        //{
        //    Car car1 = new Car();
        //    Car car2 = new Car("BRAND", "MODEL", 1249842);

        //    Car car3 = new Car();
        //    car3.Brand = "brand";
        //    car3.Model = "model";
        //    car3.Speed = 3492477;


        //    car1.PrintInfo();
        //    car2.PrintInfo();
        //    car3.PrintInfo();
        //    Car.GetTotalCars();

        //}

        //class Car
        //{
        //    public string Brand;
        //    public string Model;

        //    public int Speed;
        //    public static int totalCarsCreated;
        //    //конструктор без параметров
        //    public Car()
        //    {
        //        Brand = "Неизвестно";
        //        Model = "Неизвестна";
        //        Speed = 0;
        //        totalCarsCreated += 1;

        //        Console.WriteLine("Создана машина по умолчанию");
        //    }

        //    //Конструктор с параметрами для бренда и модели
        //    public Car(string brand, string model, int speed)
        //    {
        //        Brand = brand;
        //        Model = model;
        //        Speed = speed;
        //        totalCarsCreated += 1;

        //        Console.WriteLine("Присвоены бренд и модель and speed");
        //    }

        //    public static void GetTotalCars()
        //    {
        //        Console.WriteLine($"КОЛИЧЕство машин {totalCarsCreated} ");
        //    }
        //    public void PrintInfo()
        //    {
        //        Console.WriteLine($"Бренд: {Brand}. Модель: {Model}. Speed: {Speed}");
        //    }

        //}







        //2 задание
        //    static void Main(string[] args)
        //    {
        //        student student1 = new student();
        //        student student2 = new student("Анна");
        //        student student3 = new student("Ivan", 18);

        //        student1.PrinInfo();
        //        student2.PrinInfo();
        //        student3.PrinInfo();
        //        student.GetTotalStudents();
        //    }
        //}
        //class student
        //{
        //    public string Name;
        //    public int Age;
        //    public string Group;
        //    public double AverageGrade;

        //    public static int totalStudents;


        //    // Конструктор без параметров
        //    public student()
        //    {
        //        Name = "Неизвестно";
        //        Age = 18;
        //        Group = "Неищвестно";
        //        AverageGrade = 0;
        //        Console.WriteLine("Создан студент по умолчанию");
        //        totalStudents++;
        //    }

        //    public student(string name) : this()
        //    {
        //        Name = name;
        //        Age = 18;
        //        Console.WriteLine("Присвено имя");

        //    }
        //    //конструктор со всем параметрами
        //    public student(string name, int age) : this() 
        //    {
        //        Name = name;
        //        Age = age;


        //        Console.WriteLine("Заполнены все поля студента");
        //    }

        //    public static void GetTotalStudents()
        //    {
        //        Console.WriteLine($" Общее количество студентов {totalStudents} ");
        //    }
        //    public void PrinInfo()
        //    {
        //        Console.WriteLine($" Имя студента:{Name}. Возраст: {Age}. Группа,в которой учится:{Group}.");
        //    }










        // 3 задание
        //static void Main(string[] args)
        //{
        //    double usdRate = 90;
        //    double euroRate = 98;
        //    CurrencyConverter.SetRates(usdRate, euroRate);
        //    Console.WriteLine("сколько долларов  хотите обменять?");
        //    double usdN = Convert.ToDouble(Console.ReadLine());
        //    Console.WriteLine("сколько евро  хотите обменять?");
        //    double euroN = Convert.ToDouble(Console.ReadLine());

        //    double rubFromUsd = CurrencyConverter.ConvertUsdToRub(usdN);
        //    double rubFromEuro = CurrencyConverter.ConvertEuroToRub(euroN);

        //    Console.WriteLine($"итого рублей за евро {rubFromEuro} и за доллары {rubFromUsd}");


        //}

        //class CurrencyConverter
        //{
        //    public static double UsdToRubRate;
        //    public static double EuroToRubRate;
        //    public static void SetRates(double usdRate, double euroRate)
        //    //курсы
        //    {
        //        UsdToRubRate = usdRate;
        //        EuroToRubRate = euroRate;
        //    }

        //    public static double ConvertUsdToRub(double usd)
        //    //доллары в рубли
        //    {
        //        return usd * UsdToRubRate;
        //    }
        //    public static double ConvertEuroToRub(double euro)
        //    //евро в рубли
        //    {
        //        return euro * EuroToRubRate;
        //    }

        //}

        // 4 задание 
        class Product
        {
            public string Name;
            public double Price;
            public int Quantity;

            public static double totalRevenue;// общая выручка магазина  

            public Product(string name, double price, int quantity)
            {
                Name = name;
                Price = price;
                Quantity = quantity;


            }

            public void Sell(int soldCount)
            {
                if (soldCount <= Quantity)
                {
                    totalRevenue = soldCount * Price;
                    Quantity -= soldCount;
                    Console.WriteLine("Товар продан");
                }
                else
                {
                    Console.WriteLine("недостаточно товара");
                }
            }
            public static void GetTotalRevenue()
            {
                Console.WriteLine($"общее количество выручки {totalRevenue}");

            }
            public static void ResetRevenue()
            {
                totalRevenue = 0;
                Console.WriteLine("обнулено количество выручки");
            }

            public void PrintInfo()
            {

                Console.WriteLine($" Данные о товаре : Название: {Name}, Цена: {Price},  Количество :{Quantity}");
            }

        }


        static void Main(string[] args)
        {
            Product product1 = new Product("хлеб", 50, 10);
            Product product2 = new Product("milk", 80, 5);
            Product product3 = new Product("сыр", 200, 3);

            product1.PrintInfo();
            product2.PrintInfo();
            product3.PrintInfo();

            Console.WriteLine("сколько хотите купить хлеба?");
            int soldcount1 = Convert.ToInt32(Console.ReadLine());
            Product.GetTotalRevenue();
            product1.Sell(soldcount1);
            Console.WriteLine("сколько хотите купить молока?");
            int soldcount2 = Convert.ToInt32(Console.ReadLine());
            Product.GetTotalRevenue();
            product2.Sell(soldcount2);
            Console.WriteLine("сколько хотите купить сыра?");
            int soldcount3 = Convert.ToInt32(Console.ReadLine());
            product3.Sell(soldcount3);
            Product.GetTotalRevenue();

        }


    }
}