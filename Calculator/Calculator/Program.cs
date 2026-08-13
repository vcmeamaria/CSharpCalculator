bool keepRunning = true;

int calculationCount = 0;

List<string> history = new List<string>();

while (keepRunning)
{
    //heading

    Console.WriteLine("================================");
    Console.WriteLine("       C# CONSOLE CALCULATOR");
    Console.WriteLine("================================");

    Console.WriteLine();

    //menu

    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");
    Console.WriteLine("5. Modulus");
    Console.WriteLine("6. Power");
    Console.WriteLine("7. Square Root");
    Console.WriteLine("8. Percentage");
    Console.WriteLine("9. Calculation History");
    Console.WriteLine("10. Exit");

    Console.WriteLine();

    //prompt user for input

    Console.Write("Select an option: ");

    string? choice = Console.ReadLine();

    //check if user wants to exit

    if (choice == "10")
    {
        keepRunning = false;

        Console.WriteLine();

        Console.WriteLine("Calculation History:");
        Console.WriteLine();

        if (history.Count == 0)
        {
            Console.WriteLine("There are no records yet.");
        }
        else
        {
            int historyNumber = 1;

            foreach (string calculation in history)
            {
                Console.WriteLine($"{historyNumber}. {calculation}");
                historyNumber++;
            }
        }

        Console.WriteLine();

        Console.WriteLine($"You completed {calculationCount} calculations.");
        Console.WriteLine("Calculator closed.");

        break;
    }

    //validate menu choice

    if (choice != "1" &&
        choice != "2" &&
        choice != "3" &&
        choice != "4" &&
        choice != "5" &&
        choice != "6" &&
        choice != "7" &&
        choice != "8" &&
        choice != "9")
    {
        Console.WriteLine();
        Console.WriteLine("Invalid calculator option.");
        Console.WriteLine("Only values from 1 to 10 are valid.");
        Console.WriteLine();

        continue;
    }

    //display calculation history

    if (choice == "9")
    {
        Console.WriteLine();
        Console.WriteLine("Calculation History:");
        Console.WriteLine();

        if (history.Count == 0)
        {
            Console.WriteLine("There are no records yet.");
        }
        else
        {
            int historyNumber = 1;

            foreach (string calculation in history)
            {
                Console.WriteLine($"{historyNumber}. {calculation}");
                historyNumber++;
            }
        }

        Console.WriteLine();
        continue;
    }

    //switch expression

    string operationName = choice switch
    {
        "1" => "Addition",
        "2" => "Subtraction",
        "3" => "Multiplication",
        "4" => "Division",
        "5" => "Modulus",
        "6" => "Power",
        "7" => "Square Root",
        "8" => "Percentage",
        _ => "Unknown"
    };

    Console.WriteLine();
    Console.WriteLine($"Selected operation: {operationName}");
    Console.WriteLine();

    //prompt user for first number

    double number1;

    while (true)
    {
        Console.Write("Enter the first number: ");

        string? input1 = Console.ReadLine();

        if (double.TryParse(input1, out number1))
        {
            break;
        }

        Console.WriteLine("Invalid value. Please enter a number.");
    }

    //square root only needs one number

    double number2 = 0;

    if (choice != "7")
    {
        while (true)
        {
            Console.Write("Enter the second number: ");

            string? input2 = Console.ReadLine();

            if (double.TryParse(input2, out number2))
            {
                break;
            }

            Console.WriteLine("Invalid value. Please enter a number.");
        }
    }

    Console.WriteLine();

    //perform calculation based on user choice

    switch (choice)
    {
        case "1":

            double result = number1 + number2;

            Console.WriteLine(
                $"Result: {number1} + {number2} = {result}"
            );

            calculationCount++;

            history.Add(
                $"{number1} + {number2} = {result}"
            );

            break;

        case "2":

            result = number1 - number2;

            Console.WriteLine(
                $"Result: {number1} - {number2} = {result}"
            );

            calculationCount++;

            history.Add(
                $"{number1} - {number2} = {result}"
            );

            break;

        case "3":

            result = number1 * number2;

            Console.WriteLine(
                $"Result: {number1} * {number2} = {result}"
            );

            calculationCount++;

            history.Add(
                $"{number1} * {number2} = {result}"
            );

            break;

        case "4":

            if (number2 != 0)
            {
                result = number1 / number2;

                double roundedResult = Math.Round(result, 2);

                Console.WriteLine(
                    $"Result: {number1} / {number2} = {roundedResult}"
                );

                if (result != roundedResult)
                {
                    Console.WriteLine(
                        "This operation has been rounded to two decimal places."
                    );
                }

                calculationCount++;

                history.Add(
                    $"{number1} / {number2} = {roundedResult}"
                );
            }
            else
            {
                Console.WriteLine(
                    "Error: Division by zero is not allowed."
                );
            }

            break;

        case "5":

            if (number2 != 0)
            {
                result = number1 % number2;

                Console.WriteLine(
                    $"Result: {number1} % {number2} = {result}"
                );

                calculationCount++;

                history.Add(
                    $"{number1} % {number2} = {result}"
                );
            }
            else
            {
                Console.WriteLine(
                    "Error: Modulus by zero is not allowed."
                );
            }

            break;

        case "6":

            result = Math.Pow(number1, number2);

            Console.WriteLine(
                $"Result: {number1} to the power of {number2} = {result}"
            );

            calculationCount++;

            history.Add(
                $"{number1} to the power of {number2} = {result}"
            );

            break;

        case "7":

            if (number1 >= 0)
            {
                result = Math.Sqrt(number1);

                Console.WriteLine(
                    $"Square root of {number1} = {result}"
                );

                calculationCount++;

                history.Add(
                    $"Square root of {number1} = {result}"
                );
            }
            else
            {
                Console.WriteLine(
                    "Error: Square root cannot be calculated for a negative number."
                );
            }

            break;

        case "8":

            double percentage = (number1 / 100) * number2;

            Console.WriteLine(
                $"Result: {number1}% of {number2} = {percentage}"
            );

            calculationCount++;

            history.Add(
                $"{number1}% of {number2} = {percentage}"
            );

            break;
    }

    Console.WriteLine();

    //prompt user to return to main menu or exit

    Console.WriteLine("1. Return to main menu");
    Console.WriteLine("2. Exit");

    Console.WriteLine();

    Console.Write("Select an option: ");

    string? nextChoice = Console.ReadLine();

    if (nextChoice == "2")
    {
        keepRunning = false;

        Console.WriteLine();

        Console.WriteLine("Calculation History:");
        Console.WriteLine();

        if (history.Count == 0)
        {
            Console.WriteLine("There are no records yet.");
        }
        else
        {
            int historyNumber = 1;

            foreach (string calculation in history)
            {
                Console.WriteLine($"{historyNumber}. {calculation}");
                historyNumber++;
            }
        }

        Console.WriteLine();

        Console.WriteLine($"You completed {calculationCount} calculations.");
        Console.WriteLine("Calculator closed.");
    }

    Console.WriteLine();
}