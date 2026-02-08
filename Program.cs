namespace MathApp
{
    class MathProgram
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a decimal number: ");
            double firstNum = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter another number (Whatever you want): ");
            double secondNum = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter a base number: ");
            double WholeNumber = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter an exponent: ");
            double exponent = Convert.ToDouble(Console.ReadLine());

            double roundedResult = Math.Round(firstNum);
            double squareRootResult = Math.Sqrt(firstNum);
            double absoluteResult = Math.Abs(secondNum);
            double maxResult = Math.Max(firstNum, secondNum);
            double powerResult = Math.Pow(WholeNumber, exponent);

            Console.WriteLine("\n--- Math Class ---");
            Console.WriteLine($"Rounded value: {roundedResult}");
            Console.WriteLine($"Square root: {squareRootResult}");
            Console.WriteLine($"Absolute value: {absoluteResult}");
            Console.WriteLine($"Maximum value: {maxResult}");
            Console.WriteLine($"Result: {powerResult}");

            Console.ReadLine();
        }
    }
}
