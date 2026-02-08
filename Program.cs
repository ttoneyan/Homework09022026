using static System.Console;

RunFibonachiNumbers();
static void RunFibonachiNumbers()
{
    Write("Enter the number of Fibonacci numbers to generate:");
    if (int.TryParse(ReadLine(), out int number))
    {
        int res = GenerateFibonachiNumbers(number);
        WriteLine(res);
    }
    else
    {
        Write("Please enter a valid positive integer.");
    }
}
static int GenerateFibonachiNumbers(int number)
{
    int a = 0, b = 1, sum = 0;
    if (number <= 0) return a;
    if (number == 1) return b;
    for (int i = 2; i <= number; i++)
    {
        sum = a + b;
        a = b;
        b = sum;
    }
    return sum;
}