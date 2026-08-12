bool keepRunning = true;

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
    Console.WriteLine("6. Exit");

    Console.WriteLine();

    //prompt user for input

    Console.Write("Select an option: ");

    string? choice = Console.ReadLine();

    //check if user wants to exit

    if (choice == "6")
    {
        keepRunning = false;

        Console.WriteLine();
        Console.WriteLine("Calculator closed.");

        break;
    }

    if (choice != "1" &&
    choice != "2" &&
    choice != "3" &&
    choice != "4" &&
    choice != "5")
    {
        Console.WriteLine("Invalid calculator option.");
        Console.WriteLine();

        continue;
    }

    //prompt user for numbers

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

    double number2;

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

    Console.WriteLine();

    //perform calculation based on user choice

    switch (choice)
    {
        case "1":

            double result = number1 + number2;

            Console.WriteLine(
                $"Result: {number1} + {number2} = {result}"
            );

            break;

        case "2":

            result = number1 - number2;

            Console.WriteLine(
                $"Result: {number1} - {number2} = {result}"
            );

            break;

        case "3":

            result = number1 * number2;

            Console.WriteLine(
                $"Result: {number1} * {number2} = {result}"
            );

            break;

        case "4":

            if (number2 != 0)
            {
                result = number1 / number2;

                Console.WriteLine(
                    $"Result: {number1} / {number2} = {result}"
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
            }
            else
            {
                Console.WriteLine(
                    "Error: Modulus by zero is not allowed."
                );
            }

            break;

        default:

            Console.WriteLine("Invalid calculator option.");

            break;
    }

    Console.WriteLine();

    //prompt user to return to main menu or exit

    Console.WriteLine("1. Return to main menu");
    Console.WriteLine("2. Exit");

    Console.WriteLine();

    Console.Write("Select an option: ");

    // Read user input for next choice

    string? nextChoice = Console.ReadLine();

    if (nextChoice == "2")
    {
        keepRunning = false;

        Console.WriteLine();
        Console.WriteLine("Calculator closed.");
    }

    Console.WriteLine();
}