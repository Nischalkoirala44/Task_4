public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Task 1");

        // Student objects
        Student s1 = new Student { Name = "Rupen", Section = "L3C2", Age = 20 };
        Student s2 = new Student { Name = "Ram", Section = "L3C2", Age = 21 };

        Console.WriteLine("\nStudent 1:");
        Console.WriteLine($"Name: {s1.Name}");
        Console.WriteLine($"Section: {s1.Section}");
        Console.WriteLine($"Age: {s1.Age}");
        Console.WriteLine($"College: {Student.InstituteName}");

        Console.WriteLine("\nStudent 2:");
        Console.WriteLine($"Name: {s2.Name}");
        Console.WriteLine($"Section: {s2.Section}");
        Console.WriteLine($"Age: {s2.Age}");
        Console.WriteLine($"College: {Student.InstituteName}");

        // Task 2
        Console.WriteLine("\nTask 2");

        Calculator calc = new Calculator();
        calc.PrintWelcome();
        Console.WriteLine("\nAdd: " + calc.Add(6, 7));
        Console.WriteLine("Multiply: " + calc.Multiply(6));

        // Task 3
        Console.WriteLine("\nTask 3");

        ParameterDemo pd = new ParameterDemo();

        int n = 5;
        pd.Increase(ref n);
        Console.WriteLine("Updated Number: " + n);

        pd.GetFullName(out string fullName);
        Console.WriteLine("Full Name: " + fullName);

        int total = pd.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine("Sum: " + total);

        // Task 4
        Console.WriteLine("\nTask 4");

        Player pl1 = new Player();
        Console.WriteLine($"Name: {pl1.PlayerName}\nLevel: {pl1.Level}\nHP: {pl1.Health}");

        Player pl2 = new Player("Rupen", 5, 100);
        Console.WriteLine("\nCustom Player:");
        Console.WriteLine($"Name: {pl2.PlayerName}\nLevel: {pl2.Level}\nHP: {pl2.Health}");

        // Task 5
        Console.WriteLine("\nTask 5");

        Console.Write("Enter a day: ");
        string day = Console.ReadLine().Trim().ToLower();

        DayType type = (day == "friday" || day == "saturday") ? DayType.Weekend : DayType.Weekday;
        Console.WriteLine("Type: " + type);

        Book bk1 = new Book("Clean Code", "Robert C. Martin", 999.99);
        Book bk2 = bk1 with { Title = "The Pragmatic Programmer", Price = 799.99 };

        Console.WriteLine("\nBook 1:");
        Console.WriteLine($"{bk1.Title}, {bk1.Author}, {bk1.Price}");

        var (t, a, p) = bk2;
        Console.WriteLine("\nBook 2 (Deconstructed):");
        Console.WriteLine($"Title: {t}\nAuthor: {a}\nPrice: {p}");

        // Task 6
        Console.WriteLine("\nTask 6");

        Console.Write("Marks: ");
        bool okMarks = int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Total: ");
        bool okTotal = int.TryParse(Console.ReadLine(), out int full);

        if (!okMarks || !okTotal)
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        double percent = (double)marks / full * 100;
        Console.WriteLine("Percentage: " + percent);
    }
}