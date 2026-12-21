namespace homework
{
    //TASK 1

    class Money
    {
        public int Whole;
        public int Cents;

        public Money(int whole, int cents)
        {
            Whole = whole;
            Cents = cents;
        }

        public void SetMoney(int whole, int cents)
        {
            Whole = whole;
            Cents = cents;
        }

        public void Show()
        {
            Console.WriteLine($"{Whole}.{Cents:D2}");
        }
    }

    class Product : Money
    {
        public string Name;

        public Product(string name, int whole, int cents)
            : base(whole, cents)
        {
            Name = name;
        }

        public void ReducePrice(int amount)
        {
            int total = Whole * 100 + Cents;
            total -= amount * 100;

            if (total < 0)
                total = 0;

            Whole = total / 100;
            Cents = total % 100;
        }
    }


    //TASK 2

    class Device
    {
        public string Name;
        public string Description;

        public Device(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Device sound");
        }

        public virtual void Show()
        {
            Console.WriteLine(Name);
        }

        public virtual void Desc()
        {
            Console.WriteLine(Description);
        }
    }

    class Kettle : Device
    {
        public Kettle() : base("Kettle", "Electric kettle, 2000 W")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Whistle!");
        }
    }

    class Microwave : Device
    {
        public Microwave() : base("Microwave", "Microwave oven, 800 W")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Beep! Beep!");
        }
    }

    class Car : Device
    {
        public Car() : base("Car", "Passenger car, 1.6 engine")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Beep! Beep!");
        }
    }

    class Steamboat : Device
    {
        public Steamboat() : base("Steamboat", "Large water transport")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Toot! Toot!");
        }
    }


    //TASK 3

    class MusicalInstrument
    {
        public string Name;
        public string Description;
        public string HistoryText;

        public MusicalInstrument(string name, string description, string history)
        {
            Name = name;
            Description = description;
            HistoryText = history;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Musical sound");
        }

        public virtual void Show()
        {
            Console.WriteLine(Name);
        }

        public virtual void Desc()
        {
            Console.WriteLine(Description);
        }

        public virtual void History()
        {
            Console.WriteLine(HistoryText);
        }
    }

    class Violin : MusicalInstrument
    {
        public Violin() : base("Violin", "A four-string bowed instrument",
            "The violin appeared in Italy in the 16th century.")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("La la la");
        }
    }

    class Trombone : MusicalInstrument
    {
        public Trombone() : base("Trombone", "A brass instrument with a slide",
            "The trombone appeared in Europe in the 15th century.")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Booooom");
        }
    }

    class Ukulele : MusicalInstrument
    {
        public Ukulele() : base("Ukulele", "A small four-string instrument",
            "The ukulele appeared in Hawaii in the 19th century.")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Pling");
        }
    }

    class Cello : MusicalInstrument
    {
        public Cello() : base("Cello", "A large four-string bowed instrument",
            "The cello appeared in Italy in the 16th century.")
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Dooo!");
        }
    }


    //TASK 4

    abstract class Worker
    {
        public abstract void Print();
    }

    class President : Worker
    {
        public override void Print()
        {
            Console.WriteLine("President: manages the entire company.");
        }
    }

    class Security : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Security: protects the company.");
        }
    }

    class Manager : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Manager: organizes the work.");
        }
    }

    class Engineer : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Engineer: develops and maintains technology.");
        }
    }


    //TASK 5

    class Course
    {
        public string Name;
        public int Duration;

        public Course(string name, int duration)
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Course: {Name}, Duration: {Duration} hours";
        }
    }

    class OnlineCourse : Course
    {
        public string Platform;

        public OnlineCourse(string name, int duration, string platform)
            : base(name, duration)
        {
            Platform = platform;
        }

        public override string ToString()
        {
            return $"Course: {Name}, Duration: {Duration} hours, Platform: {Platform}";
        }
    }


    //TASK 6

    abstract class ProductDiscount
    {
        public string Name;
        public double Price;

        public ProductDiscount(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public abstract double CalculateDiscount();
    }

    class Electronics : ProductDiscount
    {
        public Electronics(string name, double price)
            : base(name, price)
        {
        }

        public override double CalculateDiscount()
        {
            return Price * 0.10;
        }
    }

    class Furniture : ProductDiscount
    {
        public Furniture(string name, double price)
            : base(name, price)
        {
        }

        public override double CalculateDiscount()
        {
            return Price * 0.15;
        }
    }


    //main

    class Program
    {
        static void Task1()
        {
            Product product = new Product("Phone", 1000, 50);

            Console.WriteLine(product.Name);
            product.Show();

            product.ReducePrice(100);

            Console.WriteLine("After discount:");
            product.Show();
        }

        static void Task2()
        {
            Device[] devices =
            {
                new Kettle(),
                new Microwave(),
                new Car(),
                new Steamboat()
            };

            foreach (Device device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine();
            }
        }

        static void Task3()
        {
            MusicalInstrument[] instruments =
            {
                new Violin(),
                new Trombone(),
                new Ukulele(),
                new Cello()
            };

            foreach (MusicalInstrument instrument in instruments)
            {
                instrument.Show();
                instrument.Desc();
                instrument.Sound();
                instrument.History();
                Console.WriteLine();
            }
        }

        static void Task4()
        {
            Worker[] workers =
            {
                new President(),
                new Security(),
                new Manager(),
                new Engineer()
            };

            foreach (Worker worker in workers)
            {
                worker.Print();
            }
        }

        static void Task5()
        {
            Course course = new Course("C#", 40);

            OnlineCourse onlineCourse =
                new OnlineCourse("Programming", 60, "Udemy");

            Console.WriteLine(course.ToString());
            Console.WriteLine(onlineCourse.ToString());
        }

        static void Task6()
        {
            List<ProductDiscount> products = new List<ProductDiscount>()
            {
                new Electronics("Laptop", 30000),
                new Electronics("Phone", 15000),
                new Furniture("Table", 5000),
                new Furniture("Chair", 2000)
            };

            foreach (ProductDiscount product in products)
            {
                Console.WriteLine(product.Name);
                Console.WriteLine("Discount: " +
                    product.CalculateDiscount());
            }
        }

        static void Main(string[] args)
        {
            // Task1();
            // Task2();
            // Task3();
            // Task4();
            // Task5();
            Task6();

        }
    }
}