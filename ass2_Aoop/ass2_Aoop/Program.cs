using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void ReverseArrayList(ArrayList list)
    {
        int start = 0;
        int end = list.Count - 1;
        while (start < end)
        {
            object temp = list[start];
            list[start] = list[end];
            list[end] = temp;
            start++;
            end--;
        }
    }
    static List<int> GetEvenNumbers(List<int> numbers)
    {
        List<int> evens = new List<int>();
        foreach (int num in numbers)
            if (num % 2 == 0) evens.Add(num);
        return evens;
    }
    public class FixedSizeList<T>
    {
        private T[] items;
        private int count = 0;
        private int capacity;

        public FixedSizeList(int capacity)
        {
            this.capacity = capacity;
            items = new T[capacity];
        }

        public void Add(T item)
        {
            if (count >= capacity)
                throw new InvalidOperationException("List is full!");
            items[count++] = item;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Invalid index!");
            return items[index];
        }
    }
    static void CountGreaterNumbers()
    {
        Console.Write("Enter size of array and number of queries: ");
        string[] first = Console.ReadLine().Split();
        int n = int.Parse(first[0]);
        int q = int.Parse(first[1]);

        int[] arr = new int[n];
        Console.WriteLine("Enter array elements:");
        string[] nums = Console.ReadLine().Split();
        for (int i = 0; i < n; i++) arr[i] = int.Parse(nums[i]);

        for (int i = 0; i < q; i++)
        {
            Console.Write("Enter X: ");
            int x = int.Parse(Console.ReadLine());
            int count = 0;
            for (int j = 0; j < n; j++)
                if (arr[j] > x) count++;
            Console.WriteLine($"Count: {count}");
        }
    }
    static bool IsPalindrome(int[] arr)
    {
        int start = 0, end = arr.Length - 1;
        while (start < end)
        {
            if (arr[start] != arr[end]) return false;
            start++; end--;
        }
        return true;
    }
    static int[] RemoveDuplicates(int[] arr)
    {
        int n = arr.Length;
        int[] temp = new int[n];
        int count = 0;

        for (int i = 0; i < n; i++)
        {
            bool isDuplicate = false;
            for (int j = 0; j < count; j++)
                if (temp[j] == arr[i]) { isDuplicate = true; break; }

            if (!isDuplicate) temp[count++] = arr[i];
        }

        int[] result = new int[count];
        for (int i = 0; i < count; i++) result[i] = temp[i];
        return result;
    }
    static void RemoveOdds(ArrayList list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
            if ((int)list[i] % 2 != 0) list.RemoveAt(i);
    }
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Reverse ArrayList");
            Console.WriteLine("2. Extract Even Numbers");
            Console.WriteLine("3. Test FixedSizeList<T>");
            Console.WriteLine("4. Count Numbers Greater Than X");
            Console.WriteLine("5. Check Palindrome Array");
            Console.WriteLine("6. Remove Duplicates from Array");
            Console.WriteLine("7. Remove Odd Numbers from ArrayList");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ArrayList list1 = new ArrayList() { 1, 2, 3, 4, 5 };
                        ReverseArrayList(list1);
                        Console.WriteLine("Reversed: " + string.Join(" ", list1.ToArray()));
                        break;

                    case "2":
                        List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6 };
                        List<int> evens = GetEvenNumbers(nums);
                        Console.WriteLine("Evens: " + string.Join(" ", evens));
                        break;

                    case "3":
                        FixedSizeList<string> fs = new FixedSizeList<string>(2);
                        fs.Add("Hello");
                        fs.Add("World");
                        Console.WriteLine(fs.Get(0) + " " + fs.Get(1));
                        break;

                    case "4":
                        CountGreaterNumbers();
                        break;

                    case "5":
                        Console.Write("Enter array size: ");
                        int size = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter elements:");
                        int[] arr = new int[size];
                        string[] parts = Console.ReadLine().Split();
                        for (int i = 0; i < size; i++) arr[i] = int.Parse(parts[i]);
                        Console.WriteLine(IsPalindrome(arr) ? "YES" : "NO");
                        break;

                    case "6":
                        int[] arrDup = { 1, 2, 2, 3, 4, 4, 5 };
                        int[] unique = RemoveDuplicates(arrDup);
                        Console.WriteLine("Unique: " + string.Join(" ", unique));
                        break;

                    case "7":
                        ArrayList listOdd = new ArrayList() { 1, 2, 3, 4, 5, 6 };
                        RemoveOdds(listOdd);
                        Console.WriteLine("No odds: " + string.Join(" ", listOdd.ToArray()));
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
