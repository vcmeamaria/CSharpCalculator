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

    //prompt user for numbers

    Console.Write("Enter the first number: ");

    double number1 = Convert.ToDouble(Console.ReadLine());

    Console.Write("Enter the second number: ");

    double number2 = Convert.ToDouble(Console.ReadLine());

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