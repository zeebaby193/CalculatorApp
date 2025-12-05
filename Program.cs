// A simple calculator application that get three input from user and ask if the user want to do another calculation. Either "Yes" or "No".

Console.Write("Welcome to the simple calculator!\n");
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
}