
using System.Text;

namespace Homework2
{
    class Program
    {
        // TASK 1
        static void Task1()
        {
            int[] A = new int[5];
            double[,] B = new double[3, 4];

            Random random = new Random();

            Console.WriteLine("Enter array A:");

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}] = ");
                A[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = Math.Round(random.NextDouble() * 100, 2);
                }
            }

            Console.WriteLine("\nArray A:");
            foreach (int x in A)
                Console.Write(x + " ");

            Console.WriteLine("\n\nArray B:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                    Console.Write(B[i, j] + "\t");

                Console.WriteLine();
            }

            double max = A[0];
            double min = A[0];
            double sum = 0;
            double product = 1;
            int evenSum = 0;
            double oddColumnsSum = 0;

            foreach (int x in A)
            {
                if (x > max) max = x;
                if (x < min) min = x;

                sum += x;
                product *= x;

                if (x % 2 == 0)
                    evenSum += x;
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (B[i, j] > max) max = B[i, j];
                    if (B[i, j] < min) min = B[i, j];

                    sum += B[i, j];
                    product *= B[i, j];

                    if (j % 2 == 0)
                        oddColumnsSum += B[i, j];
                }
            }

            Console.WriteLine("\nMaximum: " + max);
            Console.WriteLine("Minimum: " + min);
            Console.WriteLine("Total sum: " + sum);
            Console.WriteLine("Total product: " + product);
            Console.WriteLine("Even elements sum in A: " + evenSum);
            Console.WriteLine("Odd columns sum in B: " + oddColumnsSum);
        }

        // TASK 2
        static void Task2()
        {
            int[,] arr = new int[5, 5];
            Random random = new Random();

            int min = 100;
            int max = -100;
            int minIndex = 0;
            int maxIndex = 0;

            Console.WriteLine("Array:");

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    arr[i, j] = random.Next(-100, 101);

                    Console.Write(arr[i, j] + "\t");

                    int index = i * 5 + j;

                    if (arr[i, j] < min)
                    {
                        min = arr[i, j];
                        minIndex = index;
                    }

                    if (arr[i, j] > max)
                    {
                        max = arr[i, j];
                        maxIndex = index;
                    }
                }

                Console.WriteLine();
            }

            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);

            int sum = 0;

            for (int i = start + 1; i < end; i++)
            {
                sum += arr[i / 5, i % 5];
            }

            Console.WriteLine("\nMinimum: " + min);
            Console.WriteLine("Maximum: " + max);
            Console.WriteLine("Sum between them: " + sum);
        }

        // TASK 3
        static void Task3()
        {
            Console.Write("Enter text: ");
            string text = Console.ReadLine();

            Console.Write("Enter shift: ");
            int shift = int.Parse(Console.ReadLine());

            string result = Caesar(text, shift);

            Console.WriteLine("Encrypted text: " + result);

            Console.Write("Decrypt? (yes/no): ");
            string answer = Console.ReadLine();

            if (answer == "yes")
            {
                result = Caesar(result, -shift);
                Console.WriteLine("Decrypted text: " + result);
            }
        }

        // Caesar cipher
        static string Caesar(string text, int shift)
        {
            string result = "";

            shift = shift % 26;

            foreach (char c in text)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    char letter = (char)('A' + (c - 'A' + shift + 26) % 26);
                    result += letter;
                }
                else if (c >= 'a' && c <= 'z')
                {
                    char letter = (char)('a' + (c - 'a' + shift + 26) % 26);
                    result += letter;
                }
                else
                {
                    result += c;
                }
            }

            return result;
        }

        // TASK 4
        static void Task4()
        {
            Console.Write("Enter rows of matrix A: ");
            int rowsA = int.Parse(Console.ReadLine());

            Console.Write("Enter columns of matrix A: ");
            int colsA = int.Parse(Console.ReadLine());

            int[,] A = new int[rowsA, colsA];

            Console.WriteLine("Enter matrix A:");

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsA; j++)
                {
                    A[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.Write("Enter rows of matrix B: ");
            int rowsB = int.Parse(Console.ReadLine());

            Console.Write("Enter columns of matrix B: ");
            int colsB = int.Parse(Console.ReadLine());

            int[,] B = new int[rowsB, colsB];

            Console.WriteLine("Enter matrix B:");

            for (int i = 0; i < rowsB; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    B[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.Write("Enter number for multiplication: ");
            int number = int.Parse(Console.ReadLine());

            Console.WriteLine("\nMatrix A multiplied by number:");

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsA; j++)
                {
                    Console.Write(A[i, j] * number + "\t");
                }

                Console.WriteLine();
            }

            if (rowsA == rowsB && colsA == colsB)
            {
                Console.WriteLine("\nMatrix addition:");

                for (int i = 0; i < rowsA; i++)
                {
                    for (int j = 0; j < colsA; j++)
                    {
                        Console.Write(A[i, j] + B[i, j] + "\t");
                    }

                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("\nAddition is impossible!");
            }

            if (colsA == rowsB)
            {
                Console.WriteLine("\nMatrix product:");

                int[,] C = new int[rowsA, colsB];

                for (int i = 0; i < rowsA; i++)
                {
                    for (int j = 0; j < colsB; j++)
                    {
                        for (int k = 0; k < colsA; k++)
                        {
                            C[i, j] += A[i, k] * B[k, j];
                        }

                        Console.Write(C[i, j] + "\t");
                    }

                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("\nMultiplication is impossible!");
            }
        }

        // TASK 5
        static void Task5()
        {
            Console.Write("Enter expression (+ and - only): ");
            string expression = Console.ReadLine();

            int result = 0;
            int number = 0;
            int sign = 1;
            bool hasDigit = false;

            foreach (char c in expression)
            {
                if (c >= '0' && c <= '9')
                {
                    number = number * 10 + (c - '0');
                    hasDigit = true;
                }
                else if (c == '+' || c == '-')
                {
                    if (hasDigit)
                    {
                        result += number * sign;
                        number = 0;
                        hasDigit = false;
                    }

                    if (c == '+')
                        sign = 1;
                    else
                        sign = -1;
                }
                else if (c != ' ')
                {
                    Console.WriteLine("Invalid character!");
                    return;
                }
            }

            if (hasDigit)
                result += number * sign;

            Console.WriteLine("Result: " + result);
        }

        // TASK 6
        static void Task6()
        {
            Console.Write("Enter text: ");
            string text = Console.ReadLine();

            string result = "";
            bool newSentence = true;

            for (int i = 0; i < text.Length; i++)
            {
                if (newSentence && text[i] != ' ')
                {
                    result += char.ToUpper(text[i]);
                    newSentence = false;
                }
                else
                {
                    result += text[i];
                }

                if (text[i] == '.' || text[i] == '!' || text[i] == '?')
                    newSentence = true;
            }

            Console.WriteLine(result);
        }

        // TASK 7
        static void Task7()
        {
            Console.Write("Enter text: ");
            string text = Console.ReadLine();

            Console.Write("Enter forbidden word: ");
            string forbidden = Console.ReadLine();

            string result = "";
            string word = "";
            int count = 0;

            foreach (char c in text)
            {
                if (c != ' ' && c != '.' && c != ',' && c != '!' && c != '?')
                {
                    word += c;
                }
                else
                {
                    if (word == forbidden)
                    {
                        for (int i = 0; i < word.Length; i++)
                            result += "*";

                        count++;
                    }
                    else
                    {
                        result += word;
                    }

                    result += c;
                    word = "";
                }
            }

            if (word == forbidden)
            {
                for (int i = 0; i < word.Length; i++)
                    result += "*";

                count++;
            }
            else
            {
                result += word;
            }

            Console.WriteLine("\nResult: " + result);
            Console.WriteLine("Replacements: " + count);
        }

        // TASK 8
        static void Task8()
        {
            Console.Write("Enter text: ");
            string text = Console.ReadLine();

            Console.Write("Enter shift: ");
            int shift = int.Parse(Console.ReadLine());

            Console.WriteLine("Encrypted text: " + Caesar(text, shift));
        }

        // TASK 9
        static void Task9()
        {
            Console.Write("Enter rows: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Enter columns: ");
            int cols = int.Parse(Console.ReadLine());

            Console.Write("Enter multiplier: ");
            int number = int.Parse(Console.ReadLine());

            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Dimensions must be greater than 0!");
                return;
            }

            int[,] arr = new int[rows, cols];
            Random random = new Random();

            Console.WriteLine("\nResult:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    arr[i, j] = random.Next(1, 101) * number;

                    Console.Write(arr[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            //Task1();
            // Task2();
            // Task3();
            // Task4();
            // Task5();
            // Task6();
            // Task7();
            // Task8();
            Task9();
        }
    }
}
