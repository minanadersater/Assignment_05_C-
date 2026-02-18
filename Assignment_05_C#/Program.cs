namespace Assignment_05_C_
{
    class Program
    {
        #region Q1 : Day of the Week
        //enum DayOfWeek
        //{
        //    Saturday = 0,
        //    Sunday = 1,
        //    Monday = 2,
        //    Tuesday = 3,
        //    Wednesday = 4,
        //    Thursday = 5,
        //    Friday = 6
        //}

        //static void Main()
        //{
        //    Console.Write("Enter a day number (1-7): ");

        //    if (int.TryParse(Console.ReadLine(), out int dayNumber))
        //    {
        //        if (dayNumber < 1 || dayNumber > 7)
        //        {
        //            Console.WriteLine("Invalid input! Please enter a number between 1 and 7.");
        //            return;
        //        }

        //        DayOfWeek selectedDay = (DayOfWeek)(dayNumber - 1);

        //        Console.WriteLine($"Day: {selectedDay}");

        //        switch (selectedDay)
        //        {
        //            case DayOfWeek.Saturday:
        //            case DayOfWeek.Sunday:
        //                Console.WriteLine("It's the Weekend");
        //                break;

        //            default:
        //                Console.WriteLine("It's a Workday");
        //                break;
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Invalid input! Please enter a valid number.");
        //    }
        //}
        #endregion


        #region Part 2: Arrays Q1 : Array Statistics
        //static void Main()
        //{
        //    Console.Write("Enter array size: ");
        //    int size = int.Parse(Console.ReadLine());

        //    int[] numbers = new int[size];

        //    for (int i = 0; i < size; i++)
        //    {
        //        Console.Write($"Enter element [{i}]: ");
        //        numbers[i] = int.Parse(Console.ReadLine());
        //    }

        //    int sum = 0;
        //    int max = numbers[0];
        //    int min = numbers[0];

        //    for (int i = 0; i < size; i++)
        //    {
        //        sum += numbers[i];

        //        if (numbers[i] > max)
        //            max = numbers[i];

        //        if (numbers[i] < min)
        //            min = numbers[i];
        //    }

        //    double average = (double)sum / size;

        //    Console.WriteLine("\nSum     = " + sum);
        //    Console.WriteLine("Average = " + average);
        //    Console.WriteLine("Max     = " + max);
        //    Console.WriteLine("Min     = " + min);

        //    Console.Write("Reverse = ");
        //    for (int i = size - 1; i >= 0; i--)
        //    {
        //        Console.Write(numbers[i]);

        //        if (i != 0)
        //            Console.Write(", ");
        //    }
        //}

        #endregion


        #region Q2 : Student Grades Matrix


        //static void Main()
        //{
        //    int students = 3;
        //    int subjects = 4;

        //    double[,] grades = new double[students, subjects];
        //    double classTotal = 0;

        //    for (int i = 0; i < students; i++)
        //    {
        //        Console.WriteLine($"\nEnter grades for Student {i + 1}:");

        //        for (int j = 0; j < subjects; j++)
        //        {
        //            Console.Write($"Subject {j + 1}: ");
        //            grades[i, j] = Convert.ToDouble(Console.ReadLine());
        //            classTotal += grades[i, j];
        //        }
        //    }

        //    Console.WriteLine("\n--- Student Averages ---");

        //    for (int i = 0; i < students; i++)
        //    {
        //        double studentTotal = 0;

        //        for (int j = 0; j < subjects; j++)
        //        {
        //            studentTotal += grades[i, j];
        //        }

        //        double studentAverage = studentTotal / subjects;
        //        Console.WriteLine($"Student {i + 1} Average = {studentAverage}");
        //    }

        //    double classAverage = classTotal / (students * subjects);
        //    Console.WriteLine($"\nOverall Class Average = {classAverage}");
        //}

        #endregion


        #region Part 3: Functions (Methods)

        //static void Main()
        //{
        //    Console.Write("Enter first number: ");
        //    double num1 = Convert.ToDouble(Console.ReadLine());

        //    Console.Write("Enter second number: ");
        //    double num2 = Convert.ToDouble(Console.ReadLine());

        //    Console.Write("Choose operation (+, -, *, /): ");
        //    string operation = Console.ReadLine();

        //    double result = 0;
        //    bool validOperation = true;

        //    switch (operation)
        //    {
        //        case "+":
        //            result = Add(num1, num2);
        //            break;

        //        case "-":
        //            result = Subtract(num1, num2);
        //            break;

        //        case "*":
        //            result = Multiply(num1, num2);
        //            break;

        //        case "/":
        //            if (num2 == 0)
        //            {
        //                Console.WriteLine("Error: Cannot divide by zero.");
        //                validOperation = false;
        //            }
        //            else
        //            {
        //                result = Divide(num1, num2);
        //            }
        //            break;

        //        default:
        //            Console.WriteLine("Invalid operation selected.");
        //            validOperation = false;
        //            break;
        //    }

        //    if (validOperation)
        //    {
        //        Console.WriteLine($"Result = {result}");
        //    }
        //}

        //// Methods
        //static double Add(double a, double b)
        //{
        //    return a + b;
        //}

        //static double Subtract(double a, double b)
        //{
        //    return a - b;
        //}

        //static double Multiply(double a, double b)
        //{
        //    return a * b;
        //}

        //static double Divide(double a, double b)
        //{
        //    return a / b;
        //}

        #endregion

        #region  Q2 : Circle Calculator with out

        //static void Main()
        //{
        //    Console.Write("Enter circle radius: ");
        //    double radius = Convert.ToDouble(Console.ReadLine());

        //    double area;
        //    double circumference;

        //    CalculateCircle(radius, out area, out circumference);

        //    Console.WriteLine($"\nArea = {area}");
        //    Console.WriteLine($"Circumference = {circumference}");
        //}

        //static void CalculateCircle(double radius, out double area, out double circumference)
        //{
        //    area = Math.PI * radius * radius;
        //    circumference = 2 * Math.PI * radius;
        //}

        #endregion 



    }
}