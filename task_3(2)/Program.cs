using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of students: ");
        int n = int.Parse(Console.ReadLine());

        int[] marks = new int[n];

        
        Console.WriteLine("Enter marks of each student:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Student {i + 1}: ");
            marks[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nOriginal Marks:");
        foreach (int m in marks)
            Console.Write(m + " ");
        Console.WriteLine();

     
        int[] sorted = (int[])marks.Clone();
        Array.Sort(sorted);

        Console.WriteLine("\nSorted Marks:");
        foreach (int m in sorted)
            Console.Write(m + " ");
        Console.WriteLine();

        int total = 0;
        int highest = marks[0];
        int lowest = marks[0];

        foreach (int m in marks)
        {
            total += m;
            if (m > highest) highest = m;
            if (m < lowest) lowest = m;
        }

        Console.WriteLine("\n--- Summary Report ---");
        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Highest Mark: {highest}");
        Console.WriteLine($"Lowest Mark: {lowest}");

        Console.Write("\nEnter a mark to search: ");
        int searchMark = int.Parse(Console.ReadLine());

        bool found = false;
        foreach (int m in marks)
        {
            if (m == searchMark)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine("The mark exists in the list.");
        else
            Console.WriteLine("The mark does NOT exist in the list.");

       
        int[] backup = (int[])marks.Clone();
        Console.WriteLine("\nBackup of marks created successfully.");

        Console.WriteLine("\nEnter another set of marks to compare:");
        int[] marks2 = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Student {i + 1}: ");
            marks2[i] = int.Parse(Console.ReadLine());
        }

        bool equal = true;
        for (int i = 0; i < n; i++)
        {
            if (marks[i] != marks2[i])
            {
                equal = false;
                break;
            }
        }

        Console.WriteLine("\nComparison Result:");
        if (equal)
            Console.WriteLine("Both marks datasets are IDENTICAL.");
        else
            Console.WriteLine("The marks datasets are NOT identical.");
    }
}
