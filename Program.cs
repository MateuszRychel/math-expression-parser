namespace MathExpressionParser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Parser wyrażeń matematycznych z wykorzystaniem odwrotnej notacji polskiej (ONP)");
            Console.WriteLine("Podaj funkcję matematyczną do sparsowania (np. y = 4x^2 + 3x + 2):");
            string expression = Console.ReadLine();
            Console.WriteLine("Podaj wartość x:");
            int xValue = Convert.ToInt32(Console.ReadLine());
            Stack<string> operators = new Stack<string>();
            List<string> output = new List<string>();

            foreach (char character in expression)
            {
                if (character == 'x')
                {
                    expression = expression.Replace("x", xValue.ToString());
                }

                if (character == '+' || character == '-' || character == '*' || character == '/' || character == '^' || character == '(' || character == ')')
                {
                    operators.Push(character.ToString());
                }
            }

            Console.WriteLine($"Sparsowana funkcja: {expression}");
           
        }
    }
}