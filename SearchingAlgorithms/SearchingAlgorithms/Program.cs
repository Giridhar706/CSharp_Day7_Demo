using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of elements: ");
        int n = int.Parse(Console.ReadLine());

        int[] arr = new int[n];


        Console.WriteLine("Enter elements:");
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Enter element to search: ");
        int target = int.Parse(Console.ReadLine());

        
        Console.WriteLine("\nChoose Search Method:");
        Console.WriteLine("1. Linear Search");
        Console.WriteLine("2. Binary Search");
        Console.Write("Enter choice: ");
        int choice = int.Parse(Console.ReadLine());

        int index = -1;

        // 🔍 Linear Search
        if (choice == 1)
        {
            for (int i = 0; i < n; i++)
            {
                if (arr[i] == target)
                {
                    index = i;
                    break;
                }
            }
        }

        // 🔍 Binary Search (array must be sorted)
        else if (choice == 2)
        {
            int left = 0, right = n - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (arr[mid] == target)
                {
                    index = mid;
                    break;
                }
                else if (target < arr[mid])
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
        }

        else
        {
            Console.WriteLine("Invalid choice!");
            return;
        }

        if (index != -1)
            Console.WriteLine("Element found at index: " + index);
        else
            Console.WriteLine("Element not found");
    }
}
