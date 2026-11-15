namespace MathExpressionParser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Parser wyrażeń matematycznych z wykorzystaniem ONP");
            Console.WriteLine("Podaj funkcję matematyczną, np. y = 4x^2 + 3x + 2:");
            string expression = Console.ReadLine() ?? "";

            Console.WriteLine("Podaj wartość x:");
            if (!int.TryParse(Console.ReadLine(), out int xValue))
            {
                Console.WriteLine("Błąd: podaj poprawną liczbę całkowitą.");
                return;
            }

            string number = "";
            Stack<string> operators = new Stack<string>();
            List<string> output = new List<string>();
            Dictionary<char, int> precedence = new Dictionary<char, int>
            {
                { '+', 1 }, { '-', 1 }, { '*', 2 }, { '/', 2 }, { '^', 3 }
            };

            // ETAP 1: Przygotowanie wyrażenia
            expression = expression.Replace(" ", "");
            if (expression.StartsWith("y="))
            {
                expression = expression.Substring(2);
            }

            string preparedExpression = "";
            for (int i = 0; i < expression.Length; i++)
            {
                char character = expression[i];
                // Niejawne mnożenie, np. 4x -> 4*x
                if (character == 'x' && i > 0 && char.IsDigit(expression[i - 1]))
                {
                    preparedExpression += "*";
                }
                preparedExpression += character;
            }
            expression = preparedExpression;

            // ETAP 2: Konwersja do ONP (algorytm Shunting Yard)
            bool expectingNumber = true;
            for (int i = 0; i < expression.Length; i++)
            {
                char character = expression[i];
                if (char.IsDigit(character))
                {
                    if (!expectingNumber)
                    {
                        Console.WriteLine("Błąd: brakuje operatora.");
                        return;
                    }
                    number += character;
                }
                else
                {
                    // Zakończenie odczytu liczby wielocyfrowej
                    if (!string.IsNullOrEmpty(number))
                    {
                        output.Add(number);
                        number = "";
                        expectingNumber = false;
                    }

                    if (character == 'x')
                    {
                        if (!expectingNumber)
                        {
                            Console.WriteLine("Błąd: brakuje operatora.");
                            return;
                        }
                        output.Add(xValue.ToString());
                        expectingNumber = false;
                    }
                    else if (precedence.ContainsKey(character))
                    {
                        if (expectingNumber)
                        {
                            Console.WriteLine("Błąd: brakuje liczby.");
                            return;
                        }
                        // Potęgowanie jest prawostronnie łączne.
                        while (operators.Count > 0 &&
                               (precedence[operators.Peek()[0]] > precedence[character] ||
                               (precedence[operators.Peek()[0]] == precedence[character] &&
                                character != '^')))
                        {
                            output.Add(operators.Pop());
                        }
                    }
                }
            }
        }
    }
}
