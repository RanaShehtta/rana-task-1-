#part 1 : 
#problem 1
using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            int result = num1 / num2;
            Console.WriteLine("Result = " + result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Cannot divide by zero.");
        }
        finally
        {
            Console.WriteLine("Operation complete");
        }
    }
}
#problem 2
using System;

class Demo
{
    static void TestDefensiveCode()
    {
        int x, y;

        // Read X (must be positive)
        Console.Write("Enter X (positive integer): ");
        while (!int.TryParse(Console.ReadLine(), out x) || x <= 0)
        {
            Console.Write("Invalid input. Enter a positive integer for X: ");
        }

        // Read Y (must be > 1)
        Console.Write("Enter Y (integer greater than 1): ");
        while (!int.TryParse(Console.ReadLine(), out y) || y <= 1)
        {
            Console.Write("Invalid input. Enter an integer greater than 1 for Y: ");
        }

        Console.WriteLine($"X = {x}, Y = {y}");
    }

    static void Main()
    {
        TestDefensiveCode();
    }
}
# problem 3
using System;

class Program
{
    static void Main()
    {
        // Declare a nullable integer
        int? number = null;

        // Use null-coalescing operator
        int result = number ?? 10;
        Console.WriteLine("Result = " + result);

        // Demonstrate HasValue and Value
        if (number.HasValue)
        {
            Console.WriteLine("Number value = " + number.Value);
        }
        else
        {
            Console.WriteLine("Number is null, HasValue = false");
        }

        // Uncommenting the next line will cause an exception
        // Console.WriteLine(number.Value);
    }
}
# problem 4
using System;

class Program
{
    static void Main()
    {
        // Declare a 1D array of size 5
        int[] arr = new int[5] { 1, 2, 3, 4, 5 };

        try
        {
            // Try accessing an out-of-bounds index
            Console.WriteLine(arr[7]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Error: Index is out of array bounds.");
        }
    }
}
#problem 5
using System;

class Program
{
    static void Main()
    {
        int[,] arr = new int[3, 3];

        // Read values from user
        Console.WriteLine("Enter values for the 3x3 array:");
        for (int i = 0; i < arr.GetLength(0); i++)
        {
            for (int j = 0; j < arr.GetLength(1); j++)
            {
                Console.Write($"Element [{i},{j}]: ");
                arr[i, j] = int.Parse(Console.ReadLine());
            }
        }

        // Sum of each row
        Console.WriteLine("\nSum of each row:");
        for (int i = 0; i < arr.GetLength(0); i++)
        {
            int rowSum = 0;
            for (int j = 0; j < arr.GetLength(1); j++)
            {
                rowSum += arr[i, j];
            }
            Console.WriteLine($"Row {i}: {rowSum}");
        }

        // Sum of each column
        Console.WriteLine("\nSum of each column:");
        for (int j = 0; j < arr.GetLength(1); j++)
        {
            int colSum = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                colSum += arr[i, j];
            }
            Console.WriteLine($"Column {j}: {colSum}");
        }
    }
}
#problem 6
using System;

class Program
{
    static void Main()
    {
        // Create a jagged array with 3 rows of varying sizes
        int[][] jagged = new int[3][];
        jagged[0] = new int[2];
        jagged[1] = new int[3];
        jagged[2] = new int[1];

        // Populate each row with user input
        for (int i = 0; i < jagged.Length; i++)
        {
            Console.WriteLine($"Enter values for row {i}:");
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write($"Element [{i}][{j}]: ");
                jagged[i][j] = int.Parse(Console.ReadLine());
            }
        }

        // Print all values row by row
        Console.WriteLine("\nJagged Array values:");
        for (int i = 0; i < jagged.Length; i++)
        {
            Console.Write($"Row {i}: ");
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write(jagged[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}
# problem 7
using System;

class Program
{
    static void Main()
    {
        // Declare a nullable string
        string? name = null;

        Console.Write("Do you want to enter your name? (yes/no): ");
        string choice = Console.ReadLine()!;

        // Assign value conditionally based on user input
        if (choice.ToLower() == "yes")
        {
            Console.Write("Enter your name: ");
            name = Console.ReadLine();
        }

        // Using null-forgiveness operator
        Console.WriteLine("Name length: " + name!.Length);
    }
}
problem 8 
using System;

class Program
{
    static void Main()
    {
        // Boxing: value type -> object
        int x = 10;
        object obj = x;   // boxing
        Console.WriteLine("Boxed value: " + obj);

        try
        {
            // Unboxing: object -> value type
            int y = (int)obj;   // correct unboxing
            Console.WriteLine("Unboxed value: " + y);

            // Invalid unboxing
            object obj2 = "Hello";
            int z = (int)obj2;  // will throw exception
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Error: Invalid cast during unboxing.");
        }
    }
}
#problem 9
using System;

class Program
{
    // Method that calculates sum and product using out parameters
    static void SumAndMultiply(int a, int b, out int sum, out int product)
    {
        sum = a + b;       // Must initialize out parameters
        product = a * b;   // Must initialize out parameters
    }

    static void Main()
    {
        int x = 5, y = 3;
        int sumResult, productResult;

        // Call the method
        SumAndMultiply(x, y, out sumResult, out productResult);

        // Print results
        Console.WriteLine($"Sum = {sumResult}, Product = {productResult}");
    }
}
# problem 10
using System;

class Program
{
    // Method that accepts variable number of integers
    static int SumArray(params int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }

    static void Main()
    {
        // Calling with individual values
        int sum1 = SumArray(1, 2, 3, 4);
        Console.WriteLine("Sum of individual values: " + sum1);

        // Calling with an array
        int[] arr = { 5, 6, 7 };
        int sum2 = SumArray(arr);
        Console.WriteLine("Sum of array values: " + sum2);
    }
}
 # part 2 
 # Program to Print Numbers in a Range
 using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= n; i++)
        {
            Console.Write(i + (i < n ? ", " : ""));
        }
    }
}
#Program to Display Multiplication Table
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter an integer: ");
        int n = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= 12; i++)
        {
            Console.Write((n * i) + (i < 12 ? ", " : ""));
        }
    }
}
# Program to List Even Numbers
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine()!);

        for (int i = 2; i <= n; i += 2)
        {
            Console.Write(i + (i < n ? ", " : ""));
        }
    }
}
#Program to Compute Exponentiation
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter base number: ");
        int baseNum = int.Parse(Console.ReadLine()!);

        Console.Write("Enter exponent: ");
        int exp = int.Parse(Console.ReadLine()!);

        int result = 1;
        for (int i = 0; i < exp; i++)
        {
            result *= baseNum;
        }

        Console.WriteLine($"Result: {result}");
    }
}
#Program to Reverse a Text String
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine()!;
        char[] arr = input.ToCharArray();
        Array.Reverse(arr);
        Console.WriteLine(new string(arr));
    }
}
#Program to Reverse an Integer Value
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter an integer: ");
        int n = int.Parse(Console.ReadLine()!);
        int reversed = 0;

        while (n != 0)
        {
            reversed = reversed * 10 + n % 10;
            n /= 10;
        }

        Console.WriteLine("Reversed: " + reversed);
    }
}
#Program to Find Longest Distance Between Matching Elements
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine()!);
        int[] arr = new int[size];

        Console.WriteLine("Enter array elements:");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine()!);
        }

        int maxDistance = 0;
        for (int i = 0; i < size; i++)
        {
            for (int j = i + 1; j < size; j++)
            {
                if (arr[i] == arr[j])
                {
                    int distance = j - i - 1;
                    if (distance > maxDistance)
                        maxDistance = distance;
                }
            }
        }

        Console.WriteLine("Longest distance: " + maxDistance);
    }
}
# Program to Reverse Words in a Sentence 
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a sentence: ");
        string sentence = Console.ReadLine()!;
        string[] words = sentence.Split(' ');
        Array.Reverse(words);
        Console.WriteLine(string.Join(" ", words));
    }
}


