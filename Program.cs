using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        while (true)
        {
            int t;
            while (true)
            {
                Console.Write("Enter the number of test cases t (1-1000), or enter q to exit: ");
                string input = Console.ReadLine();

                if (input.ToLower() == "q")
                {
                    Console.WriteLine("Program exited");
                    return;
                }

                if (int.TryParse(input, out t) && t >= 1 && t <= 1000)
                {
                    break;
                }
                Console.WriteLine();
                Console.WriteLine("Invalid input, please enter an integer between 1 and 1000 or enter q to exit");
            }

            // Store results for all test cases
            List<string> results = new List<string>();
            bool cancelled = false;

            // Process each test case
            for (int i = 0; i < t; i++)
            {
                long n = 0; // Initialize n
                bool validInput = false;

                while (!validInput && !cancelled)
                {
                    Console.WriteLine();
                    Console.Write($"Enter the n value for test case {i + 1} (1-10^18), enter c to cancel this test: ");
                    string input = Console.ReadLine();

                    if (input.ToLower() == "c")
                    {
                        cancelled = true;
                        break;
                    }

                    if (input.ToLower() == "q")
                    {
                        Console.WriteLine("Program exited");
                        return;
                    }

                    if (long.TryParse(input, out n) && n >= 1 && n <= 1000000000000000000)
                    {
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Invalid input, please enter an integer between 1 and 10^18, enter c to cancel this test, or enter q to exit");
                    }
                }

                if (cancelled)
                {
                    Console.WriteLine("Current test batch cancelled");
                    break;
                }

                // n has been correctly assigned here
                Console.WriteLine($"Test case {i + 1} (n = {n}) ");

                // Check if no solution: odd number or n=2
                if (n % 2 != 0 || n == 2)
                {
                    Console.WriteLine("Output: -1");
                    Console.WriteLine("Explanation: Cannot be represented using combinations of 4 and 6");
                    results.Add($"Case {i + 1} n={n} No solution");
                }
                else
                {
                    // Calculate minimum number of ships (prefer Type B ships)
                    long minShips;
                    long minA, minB;
                    long remainder = n % 6;

                    if (remainder == 0)
                    {
                        minB = n / 6;
                        minA = 0;
                        minShips = minB;
                    }
                    else if (remainder == 2)
                    {
                        minB = n / 6 - 1;
                        minA = 2;
                        minShips = minA + minB;
                    }
                    else // remainder == 4
                    {
                        minB = n / 6;
                        minA = 1;
                        minShips = minA + minB;
                    }

                    // Calculate maximum number of ships (prefer Type A ships)
                    long maxShips = n / 4;
                    long maxA = maxShips;
                    long maxB = 0;
                    long remaining = n % 4;

                    if (remaining == 2)
                    {
                        maxA = n / 4 - 1;
                        maxB = 1;
                        maxShips = maxA + maxB;
                    }

                    // Output results
                    Console.WriteLine();
                    Console.WriteLine($"Minimum ships: {minShips}");
                    Console.WriteLine($"Combination: {minA} Type A ships + {minB} Type B ships = {minA}×4 + {minB}×6 = {minA * 4 + minB * 6}");
                    Console.WriteLine();
                    Console.WriteLine($"Maximum ships: {maxShips}");
                    Console.WriteLine($"Combination: {maxA} Type A ships + {maxB} Type B ships = {maxA}×4 + {maxB}×6 = {maxA * 4 + maxB * 6}");
                    Console.WriteLine();
                    Console.WriteLine($"Output: {minShips} {maxShips}");

                    // Save results for summary
                    results.Add($"Case {i + 1} n={n} Min: {minShips}({minA} x A and {minB} x B) Max: {maxShips}({maxA}x A and {maxB}x B)");
                }
                Console.WriteLine();
            }

            // Output summary information
            if (results.Count > 0)
            {
                Console.WriteLine("Summary Results:");
                foreach (string result in results)
                {
                    Console.WriteLine(result);
                }
                Console.WriteLine($"Total {results.Count} test cases processed");
            }
            else
            {
                Console.WriteLine("No test cases processed");
            }

            // Ask whether to continue with new tests
            Console.WriteLine();
            Console.Write("Press Enter to start new tests, or enter q to exit: ");
            string choice = Console.ReadLine();
            if (choice.ToLower() == "q")
            {
                Console.WriteLine("Program exited");
                break;
            }
        }
    }
}