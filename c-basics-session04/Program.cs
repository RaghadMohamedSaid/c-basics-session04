
using System;

class Program
{
    // Q3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Q4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Q5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    // Q6
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    // Q7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // Q8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // Q9
    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        else
        {
            price = 0;
            return false;
        }
    }

    // Q10
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Pages: " + pages);
    }

    // Q11
    static void PrintBookInfoQ11(string title, int pages = 300)
    {
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Pages: " + pages);
    }

    // Q13
    static void PrintAllTitles(params string[] titles)
    {
        foreach (string title in titles)
        {
            Console.WriteLine(title);
        }
    }

    static void Main()
    {
        // Q1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        // Q2
        int[,] shelfCopies =
        {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine(shelfCopies[1, 0]);

        // Q3
        PrintWelcomeMessage();

        // Q4
        PrintBookTitle("Clean Code");

        // Q5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);
        // Expected Output: 400  -> pass variable by value


        // Q6
        double[] discountPrices = { 25.5, 40.0 };
        ApplyDiscount(discountPrices);
        Console.WriteLine(discountPrices[0]);
        // Expected Output: 20.5 -> Arrays are always passed by reference


        // Q7
        int bonusPages = 400;
        AddBonusPagesByRef(ref bonusPages);
        Console.WriteLine(bonusPages);
        // Expected Output: 450 -> pass variable by reference  different : Q5 -> by value , Q7 -> by reference


        // Q8
        double[] newPrices = { 25.5, 40.0 };
        ReplaceArray(ref newPrices);
        Console.WriteLine(newPrices.Length);
        // Expected Output: 3

        // Q9
        if (TryGetPrice("Clean Code", out double price))
        {
            Console.WriteLine(price);
        }

        // Q10
        PrintBookInfo("Clean Code");
        PrintBookInfo("C# in Depth", 500);

        // Q11
        PrintBookInfoQ11(pages: 450, title: "Design Patterns");

        // Q12
        PrintAllTitles(
            "Clean Code",
            "C# in Depth",
            "Design Patterns"
        );
    }
}
