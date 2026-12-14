namespace MyTasks
{
    class Homework
    {
        // TASK 3
        public static void Task3()
        {
            //Цей dictionary писав чат гпт
            Dictionary<char, string> morse = new Dictionary<char, string>()
            {
                {'A', ".-"}, {'B', "-..."}, {'C', "-.-."},
                {'D', "-.."}, {'E', "."}, {'F', "..-."},
                {'G', "--."}, {'H', "...."}, {'I', ".."},
                {'J', ".---"}, {'K', "-.-"}, {'L', ".-.."},
                {'M', "--"}, {'N', "-."}, {'O', "---"},
                {'P', ".--."}, {'Q', "--.-"}, {'R', ".-."},
                {'S', "..."}, {'T', "-"}, {'U', "..-"},
                {'V', "...-"}, {'W', ".--"}, {'X', "-..-"},
                {'Y', "-.--"}, {'Z', "--.."},
                {'0', "-----"}, {'1', ".----"}, {'2', "..---"},
                {'3', "...--"}, {'4', "....-"}, {'5', "....."},
                {'6', "-...."}, {'7', "--..."}, {'8', "---.."},
                {'9', "----."}
            };

            Console.Write("Enter text: ");
            string text = Console.ReadLine().ToUpper();

            string result = "";

            foreach (char c in text)
            {
                if (c == ' ')
                {
                    result += " / ";
                }
                else if (morse.ContainsKey(c))
                {
                    result += morse[c] + " ";
                }
            }

            Console.WriteLine("Morse code: " + result);
        }

        // TASK 4
        public static void Task4()
        {
            //Цей тоже
            Dictionary<string, char> morse = new Dictionary<string, char>()
            {
                {".-", 'A'}, {"-...", 'B'}, {"-.-.", 'C'},
                {"-..", 'D'}, {".", 'E'}, {"..-.", 'F'},
                {"--.", 'G'}, {"....", 'H'}, {"..", 'I'},
                {".---", 'J'}, {"-.-", 'K'}, {".-..", 'L'},
                {"--", 'M'}, {"-.", 'N'}, {"---", 'O'},
                {".--.", 'P'}, {"--.-", 'Q'}, {".-.", 'R'},
                {"...", 'S'}, {"-", 'T'}, {"..-", 'U'},
                {"...-", 'V'}, {".--", 'W'}, {"-..-", 'X'},
                {"-.--", 'Y'}, {"--..", 'Z'},
                {"-----", '0'}, {".----", '1'}, {"..---", '2'},
                {"...--", '3'}, {"....-", '4'}, {".....", '5'},
                {"-....", '6'}, {"--...", '7'}, {"---..", '8'},
                {"----.", '9'}
            };

            Console.Write("Enter morse code: ");
            string text = Console.ReadLine();

            string[] words = text.Split('/');
            string result = "";

            foreach (string word in words)
            {
                string[] letters = word.Split(
                    new char[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                foreach (string letter in letters)
                {
                    if (morse.ContainsKey(letter))
                    {
                        result += morse[letter];
                    }
                }

                result += " ";
            }

            Console.WriteLine("Text: " + result);
        }

        // TASK 5
        public static void Task5()
        {
            Book book = new Book(
                "Toreadory z Vasiukivky", "Vsevolod Nestayko", "Funny actions"
            );

            Member member = new Member("Bobchik", 123);

            Work work = new Work();

            Console.WriteLine("Library");

            book.Show();
            member.Show();

            work.TakeBook(book, member);

            Console.WriteLine();

            work.ReturnBook(book, member);
        }

        // TASK 5

        class Book
        {
            public string Name;
            public string Author;
            public string Genre;
            public bool Taken = false;

            public Book(string name, string author, string genre)
            {
                Name = name;
                Author = author;
                Genre = genre;
            }

            public void Show()
            {
                Console.WriteLine("Book: " + Name);
                Console.WriteLine("Author: " + Author);
                Console.WriteLine("Genre: " + Genre);
            }
        }

        class Member
        {
            public string Name;
            public int Number;

            public Member(string name, int number)
            {
                Name = name;
                Number = number;
            }

            public void Show()
            {
                Console.WriteLine("Member: " + Name);
                Console.WriteLine("Ticket number: " + Number);
            }
        }

        class Work
        {
            public void TakeBook(Book book, Member member)
            {
                if (book.Taken == false)
                {
                    book.Taken = true;
                    Console.WriteLine(member.Name + " took " + book.Name);
                }
                else
                {
                    Console.WriteLine("Book is already taken");
                }
            }

            public void ReturnBook(Book book, Member member)
            {
                if (book.Taken == true)
                {
                    book.Taken = false;
                    Console.WriteLine(member.Name + " returned " + book.Name);
                }
                else
                {
                    Console.WriteLine("Book was not taken");
                }
            }
        }

        // TASK 6
        public static void Task6()
        {
            List<MyTask> tasks = new List<MyTask>();

            tasks.Add(new MyTask("Domashka", "Do C# homework"));
            tasks.Add(new MyTask("Rofl", "Create alarm based on esp32"));
            tasks.Add(new MyTask("Domashka v shkolu", "Algebra do task #67"));

            tasks[0].ChangeStatus(TaskStatus.InProgress);
            tasks[1].ChangeStatus(TaskStatus.Completed);
            tasks[2].ChangeStatus(TaskStatus.Deferred);

            Console.WriteLine("All tasks:");

            foreach (MyTask task in tasks)
            {
                task.Show();
            }

            Console.WriteLine("\nCompleted tasks:");

            foreach (MyTask task in tasks)
            {
                if (task.Status == TaskStatus.Completed)
                {
                    task.Show();
                }
            }
        }

        // TASK 6

        enum TaskStatus
        {
            NotStarted,
            InProgress,
            Completed,
            Deferred
        }

        class MyTask
        {
            public string Name;
            public string Description;
            public TaskStatus Status;

            public MyTask(string name, string description)
            {
                Name = name;
                Description = description;
                Status = TaskStatus.NotStarted;
            }

            public void ChangeStatus(TaskStatus status)
            {
                Status = status;
            }

            public void Show()
            {
                Console.WriteLine("Name: " + Name);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Status: " + Status);
                Console.WriteLine();
            }
        }
    }

    // MAIN
    class Program
    {
        static void Main(string[] args)
        {
            //Homework.Task3();
            //Homework.Task4();
            //Homework.Task5();
            Homework.Task6();
        }
    }
}
