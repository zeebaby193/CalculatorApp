// A simple calculator application that get three input from user and ask if the user want to do another calculation. Either "Yes" or "No".

/*Console.Write("Welcome to the simple calculator!\n");
Console.Write("Enter first number: ");
double num1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter your operator (+, -, *, /, %):");
char op = Console.ReadLine()[0];
Console.Write("Enter second number: ");
double num2 = Convert.ToDouble(Console.ReadLine());
double result = 0;
switch (op)
{
    case '+':
        result = num1 + num2;
        break;
    case '-':
        result = num1 - num2;
        break;
    case '*':
        result = num1 * num2;
        break;
    case '/':
        if (num2 != 0)
            result = num1 / num2;
        else
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
            return;
        }
        break;
    case '%':
        result = num1 % num2;
        break;
    default:
        Console.WriteLine("Error: Invalid operator.");
        return;
}
Console.WriteLine($"Result: {num1} {op} {num2} = {result}");

Console.Write("Do you want to perform another calculation? (Yes/No): ");
string response = Console.ReadLine();
if (response.Equals("Yes", StringComparison.OrdinalIgnoreCase))
{
    // Restart the application
    System.Diagnostics.Process.Start(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
}
else
{
    Console.WriteLine("Thank you for using the calculator. Goodbye!");
}*/

// A simple calculator application that get three input from user and ask if the user want to do another calculation. Either "Yes" or "No". Using functions and also try to handle an exception.

Calculator();

void Calculator()
{
    Console.Write("Welcome to my simple calculator app!\n");

    bool flag = true;

    do
    {
        try
        {
            Console.Write("Enter your first operand: ");
            double firstOperand = Convert.ToDouble(Console.ReadLine()!);

            Console.Write("Enter your operator: ");
            string op = Console.ReadLine()!;

            Console.Write("Enter your second operand: ");
            double secondOperand = Convert.ToDouble(Console.ReadLine()!);

            double result = CalculateEngine(firstOperand, op, secondOperand);
            Console.WriteLine($"Result: {firstOperand} {op} {secondOperand} = {result}");

            Console.Write("Do you want to perform another calculation? (Yes/No): ");

            if (Console.ReadLine()!.Trim().ToLower() != "yes")
            {
                flag = false;
            }
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}. Please enter a valid number.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}.");
        }
    
    } while (flag);
}  

double CalculateEngine(double argOperand1, string argOp, double argOperand2)
{
    double result = argOp switch
    {
        "+" => argOperand1 + argOperand2,
        "-" => argOperand1 - argOperand2,
        "*" => argOperand1 * argOperand2,
        "/" => argOperand1 / argOperand2,
        "%" => argOperand1 % argOperand2,
        _ => throw new InvalidOperationException("Invalid operator"),
    };

    return result;
}
