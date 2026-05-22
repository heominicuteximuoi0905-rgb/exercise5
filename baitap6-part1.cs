using System;
using System.Collections.Generic;
using System.Linq;

namespace ArrayFunctions
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rd = new Random();

            // Create random array
            int[] arr = new int[10];

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rd.Next(1, 20);
            }

            int choice;

            do
            {
                Console.Clear();
                Console.WriteLine("===== ARRAY MENU =====");
                DisplayArray(arr);

                Console.WriteLine("\n1. Calculate average");
                Console.WriteLine("2. Check if value exists");
                Console.WriteLine("3. Find index of element");
                Console.WriteLine("4. Remove specific element");
                Console.WriteLine("5. Find max and min");
                Console.WriteLine("6. Reverse array");
                Console.WriteLine("7. Find duplicate values");
                Console.WriteLine("8. Remove duplicate values");
                Console.WriteLine("0. Exit");

                Console.Write("\nChoose: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Average = " + Average(arr));
                        break;

                    case 2:
                        Console.Write("Enter value: ");
                        int value = int.Parse(Console.ReadLine());

                        if (Contains(arr, value))
                            Console.WriteLine("Value exists.");
                        else
                            Console.WriteLine("Value not found.");

                        break;

                    case 3:
                        Console.Write("Enter value: ");
                        value = int.Parse(Console.ReadLine());

                        int index = FindIndex(arr, value);

                        if (index != -1)
                            Console.WriteLine("Index: " + index);
                        else
                            Console.WriteLine("Not found");

                        break;

                    case 4:
                        Console.Write("Enter value to remove: ");
                        value = int.Parse(Console.ReadLine());

                        arr = RemoveElement(arr, value);

                        Console.WriteLine("Updated array:");
                        DisplayArray(arr);

                        break;

                    case 5:
                        Console.WriteLine("Max = " + arr.Max());
                        Console.WriteLine("Min = " + arr.Min());
                        break;

                    case 6:
                        ReverseArray(arr);

                        Console.WriteLine("Reversed array:");
                        DisplayArray(arr);
                        break;

                    case 7:
                        FindDuplicates(arr);
                        break;

                    case 8:
                        arr = RemoveDuplicates(arr);

                        Console.WriteLine("Array after removing duplicates:");
                        DisplayArray(arr);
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


        // Display array
        static void DisplayArray(int[] arr)
        {
            Console.Write("Array: ");

            foreach (int x in arr)
                Console.Write(x + " ");

            Console.WriteLine();
        }


        //1 Average
        static double Average(int[] arr)
        {
            return arr.Average();
        }


        //2 Contains
        static bool Contains(int[] arr, int value)
        {
            return arr.Contains(value);
        }


        //3 Find index
        static int FindIndex(int[] arr, int value)
        {
            return Array.IndexOf(arr, value);
        }


        //4 Remove element
        static int[] RemoveElement(int[] arr, int value)
        {
            List<int> list = arr.ToList();

            list.Remove(value);

            return list.ToArray();
        }


        //6 Reverse
        static void ReverseArray(int[] arr)
        {
            Array.Reverse(arr);
        }


        //7 Find duplicates
        static void FindDuplicates(int[] arr)
        {
            var duplicates =
                arr.GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);

            Console.Write("Duplicate values: ");

            foreach (var x in duplicates)
                Console.Write(x + " ");

            Console.WriteLine();
        }


        //8 Remove duplicates
        static int[] RemoveDuplicates(int[] arr)
        {
            return arr.Distinct().ToArray();
        }
    }
}