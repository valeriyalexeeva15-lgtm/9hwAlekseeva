using MyClass;
namespace _9hwAlekseeva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            MathTools math = new MathTools();
            Console.WriteLine($"7 + 3 = {math.Add(7, 3)}");
            Console.WriteLine($"7 * 3 = {math.Multiply(7, 3)}");
            int x = 10, y = 20;
            int sum = math.Add(x, y);
            int product = math.Multiply(x, y);
            Console.WriteLine($"\nx = {x}, y = {y}");
            Console.WriteLine($"x + y = {sum}");
            Console.WriteLine($"x * y = {product}");
            Console.WriteLine($"(x + y) * 2 = {math.Multiply(sum, 2)}");
        }
    }
}
