using System;

namespace SearchAndSort
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1. Bubble Sort (10 integers)");
                Console.WriteLine("2. Linear Search (find word in sentence)");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        BubbleSortProgram();
                        break;

                    case 2:
                        LinearSearchProgram();
                        break;

                    case 0:
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }

                Console.WriteLine("\nPress any key...");
                Console.ReadKey();

            } while (choice != 0);
        }


        // Exercise 1
        static void BubbleSortProgram()
        {
            int[] numbers = new int[10];

            Console.WriteLine("\nEnter 10 integers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Number " + (i + 1) + ": ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            BubbleSort(numbers);

            Console.WriteLine("\nSorted array:");

            foreach (int n in numbers)
            {
                Console.Write(n + " ");
            }

            Console.WriteLine();
        }


        static void BubbleSort(int[] arr)
        {
            int temp;

            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }



        // Exercise 2
        static void LinearSearchProgram()
        {
            Console.Write("\nEnter a sentence: ");
            string sentence = Console.ReadLine();

            Console.Write("Enter a word to search: ");
            string word = Console.ReadLine();

            string[] words = sentence.Split(' ');

            int index = LinearSearch(words, word);

            if (index != -1)
            {
                Console.WriteLine("Word found at position: " + index);
            }
            else
            {
                Console.WriteLine("Word not found.");
            }
        }


        static int LinearSearch(string[] arr, string target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].ToLower() == target.ToLower())
                {
                    return i;
                }
            }

            return -1;
        }
    }
}