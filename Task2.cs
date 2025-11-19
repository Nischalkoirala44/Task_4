public class Calculator
{
    public void PrintWelcome() => Console.WriteLine("Welcome to the calculator");

    public int Add(int a, int b) => a + b;

    public int Multiply(int x, int y = 1) => x * y;
}