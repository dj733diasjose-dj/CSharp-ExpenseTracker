// Expense Tracker 
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Expense Tracker ");

        // Expense count
        int count = GetExpenseCount();

        // Expense data
        string[] names = new string[count];
        double[] amounts = new double[count];

        EnterExpenses(names, amounts);

        // Calculating and displaying summary
        double total = CalculateTotal(amounts);
        ShowSummary(names, amounts, total);

        // Warning if overspending
        CheckSpending(total);

        // Filter large expenses
        FilterExpenses(names, amounts);

        Console.WriteLine("\nThank you for using Expense Tracker!");
    }

    // Method 1: Ask user for expense count
    static int GetExpenseCount()
    {
        Console.Write("How many expenses do you want to enter? ");
        return Convert.ToInt32(Console.ReadLine());
    }

    // Method 2: Get names and amounts
    static void EnterExpenses(string[] names, double[] amounts)
    {
        for (int i = 0; i < names.Length; i++)
        {
            Console.Write($"\nEnter name for expense #{i + 1}: ");
            names[i] = Console.ReadLine();

            Console.Write($"Enter amount for {names[i]}: ");
            amounts[i] = Convert.ToDouble(Console.ReadLine());

            if (amounts[i] == 0)
            {
                Console.WriteLine("⚠️ Warning: Expense amount is ₹0 — please check!");
            }
        }
    }

    // Method 3: Calculate total
    static double CalculateTotal(double[] amounts)
    {
        double total = 0;
        for (int i = 0; i < amounts.Length; i++)
        {
            total += amounts[i];
        }
        return total;
    }

    // Method 4: Show summary
    static void ShowSummary(string[] names, double[] amounts, double total)
    {
        Console.WriteLine("\n=== Expense Summary ===");
        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine($"{names[i]} : ₹{amounts[i]}");
        }
        Console.WriteLine("-----------------------");
        Console.WriteLine($"Total Expenses: ₹{total}");
    }

    // Method 5: Check spending
    static void CheckSpending(double total)
    {
        if (total > 1000)
            Console.WriteLine("⚠️ You spent more than ₹1000 today!");
        else
            Console.WriteLine("✅ Spending is under control!");
    }

    // Method 6: Filter expenses
    static void FilterExpenses(string[] names, double[] amounts)
    {
        Console.Write("\nEnter a minimum amount to filter expenses: ");
        double minAmount = Convert.ToDouble(Console.ReadLine());
        bool found = false;

        Console.WriteLine($"\nExpenses above ₹{minAmount}:");
        for (int i = 0; i < names.Length; i++)
        {
            if (amounts[i] > minAmount)
            {
                Console.WriteLine($"{names[i]} : ₹{amounts[i]}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No expenses found above that amount.");
        }
    }
}
