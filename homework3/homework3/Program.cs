namespace homework3
{
    class Program
    {
        // TASK 1
        static void Task1()
        {
            Console.Write("Enter square size: ");
            int size = int.Parse(Console.ReadLine());

            Console.Write("Enter symbol: ");
            char symbol = char.Parse(Console.ReadLine());

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                    Console.Write(symbol + " ");

                Console.WriteLine();
            }
        }

        // TASK 2
        static bool IsPalindrome(int number)
        {
            int original = number;
            int reversed = 0;

            while (number > 0)
            {
                reversed = reversed * 10 + number % 10;
                number /= 10;
            }

            return original == reversed;
        }

        static void Task2()
        {
            Console.Write("Enter number: ");
            int number = int.Parse(Console.ReadLine());

            if (number >= 0 && IsPalindrome(number))
                Console.WriteLine("Number is palindrome");
            else
                Console.WriteLine("Number is not palindrome");
        }

        // TASK 3
        static int[] FilterArray(int[] original, int[] filter)
        {
            int count = 0;

            for (int i = 0; i < original.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < filter.Length; j++)
                    if (original[i] == filter[j])
                        found = true;

                if (!found)
                    count++;
            }

            int[] result = new int[count];
            int index = 0;

            for (int i = 0; i < original.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < filter.Length; j++)
                    if (original[i] == filter[j])
                        found = true;

                if (!found)
                    result[index++] = original[i];
            }

            return result;
        }

        static void Task3()
        {
            Console.Write("Enter original array size: ");
            int size = int.Parse(Console.ReadLine());

            int[] original = new int[size];

            Console.WriteLine("Enter original array:");

            for (int i = 0; i < size; i++)
                original[i] = int.Parse(Console.ReadLine());

            Console.Write("Enter filter array size: ");
            int filterSize = int.Parse(Console.ReadLine());

            int[] filter = new int[filterSize];

            Console.WriteLine("Enter filter array:");

            for (int i = 0; i < filterSize; i++)
                filter[i] = int.Parse(Console.ReadLine());

            int[] result = FilterArray(original, filter);

            Console.WriteLine("Result:");

            for (int i = 0; i < result.Length; i++)
                Console.Write(result[i] + " ");

            Console.WriteLine();
        }

        // TASK 4
        static void Task4()
        {
            string name = "";
            string path = "";
            string description = "";
            string ip = "";

            void ReadData()
            {
                Console.Write("Enter website name: ");
                name = Console.ReadLine();

                Console.Write("Enter website path: ");
                path = Console.ReadLine();

                Console.Write("Enter description: ");
                description = Console.ReadLine();

                Console.Write("Enter IP address: ");
                ip = Console.ReadLine();
            }

            void SetName(string newName)
            {
                name = newName;
            }

            ReadData();

            Console.WriteLine("\nWebsite information:");
            Console.WriteLine($"Name: {name}\nPath: {path}\nDescription: {description}\nIP: {ip}");

            Console.WriteLine("\nWebsite name: " + name);

            Console.Write("Enter new website name: ");
            SetName(Console.ReadLine());

            Console.WriteLine("\nUpdated website:");
            Console.WriteLine($"Name: {name}\nPath: {path}\nDescription: {description}\nIP: {ip}");
        }

        // TASK 5
        static void Task5()
        {
            string name = "";
            int year = 0;
            string description = "";
            string phone = "";
            string email = "";

            void ReadData()
            {
                Console.Write("Enter magazine name: ");
                name = Console.ReadLine();

                Console.Write("Enter foundation year: ");
                year = int.Parse(Console.ReadLine());

                Console.Write("Enter description: ");
                description = Console.ReadLine();

                Console.Write("Enter phone: ");
                phone = Console.ReadLine();

                Console.Write("Enter email: ");
                email = Console.ReadLine();
            }

            ReadData();

            Console.WriteLine("\nMagazine information:");
            Console.WriteLine($"Name: {name}\nYear: {year}\nDescription: {description}\nPhone: {phone}\nEmail: {email}");

            Console.WriteLine("\nMagazine name: " + name);

            Console.Write("Enter new magazine name: ");
            name = Console.ReadLine();

            Console.WriteLine("\nUpdated magazine:");
            Console.WriteLine($"Name: {name}\nYear: {year}\nDescription: {description}\nPhone: {phone}\nEmail: {email}");
        }

        // TASK 6
        static void Task6()
        {
            string name = "";
            string address = "";
            string description = "";
            string phone = "";
            string email = "";

            void ReadData()
            {
                Console.Write("Enter store name: ");
                name = Console.ReadLine();

                Console.Write("Enter address: ");
                address = Console.ReadLine();

                Console.Write("Enter description: ");
                description = Console.ReadLine();

                Console.Write("Enter phone: ");
                phone = Console.ReadLine();

                Console.Write("Enter email: ");
                email = Console.ReadLine();
            }

            ReadData();

            Console.WriteLine("\nStore information:");
            Console.WriteLine($"Name: {name}\nAddress: {address}\nDescription: {description}\nPhone: {phone}\nEmail: {email}");

            Console.WriteLine("\nStore name: " + name);

            Console.Write("Enter new store name: ");
            name = Console.ReadLine();

            Console.WriteLine("\nUpdated store:");
            Console.WriteLine($"Name: {name}\nAddress: {address}\nDescription: {description}\nPhone: {phone}\nEmail: {email}");
        }

        // TASK 7
        static void Task7()
        {
            try
            {
                int volume = 0;
                int currentVolume = 0;
                string material = "Unknown";

                void Fill(int amount)
                {
                    if (amount <= 0)
                        throw new ArgumentException("Amount must be greater than 0");

                    if (amount > volume - currentVolume)
                        Console.WriteLine("Reservoir overflow!");
                    else
                    {
                        currentVolume += amount;
                        Console.WriteLine("Reservoir filled successfully!");
                    }
                }

                void Empty()
                {
                    currentVolume = 0;
                    Console.WriteLine("Reservoir emptied!");
                }

                Console.WriteLine("Choose variant:");
                Console.WriteLine("1 - Volume");
                Console.WriteLine("2 - Volume and material");
                Console.WriteLine("3 - Volume, material and state");
                Console.Write("Choose: ");

                int choice = int.Parse(Console.ReadLine());

                Console.Write("Enter volume: ");
                volume = int.Parse(Console.ReadLine());

                if (volume <= 0)
                    throw new ArgumentException("Volume must be greater than 0");

                if (choice == 2 || choice == 3)
                {
                    Console.Write("Enter material: ");
                    material = Console.ReadLine();
                }

                if (choice == 3)
                {
                    Console.Write("Is reservoir filled? (1 - yes, 0 - no): ");
                    int state = int.Parse(Console.ReadLine());

                    if (state == 1)
                        currentVolume = volume;
                }
                else if (choice != 1 && choice != 2)
                {
                    Console.WriteLine("Wrong choice!");
                    return;
                }

                Console.WriteLine($"\nVolume: {volume}\nMaterial: {material}\nCurrent volume: {currentVolume}");

                Console.WriteLine("\n1 - Fill reservoir");
                Console.WriteLine("2 - Empty reservoir");
                Console.Write("Choose: ");

                int option = int.Parse(Console.ReadLine());

                if (option == 1)
                {
                    Console.Write("Enter amount: ");
                    int amount = int.Parse(Console.ReadLine());
                    Fill(amount);
                }
                else if (option == 2)
                    Empty();

                Console.WriteLine($"\nVolume: {volume}\nMaterial: {material}\nCurrent volume: {currentVolume}");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        // MAIN
        static void Main(string[] args)
        {
            // Task1();
            // Task2();
            // Task3();
            // Task4();
            // Task5();
            // Task6();
            Task7();
        }
    }
}
