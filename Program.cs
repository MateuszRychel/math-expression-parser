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
                { '+', 1 },
                { '-', 1 },
                { '*', 2 },
                { '/', 2 },
                { '^', 3 }
            };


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
                if (character == 'x' && i > 0 &&
                    char.IsDigit(expression[i - 1]))
                {
                    preparedExpression += "*";
                }

                preparedExpression += character;
            }

            expression = preparedExpression;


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

                    // Podstawienie wartości zmiennej x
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

                    // Obsługa operatorów matematycznych
                    else if (precedence.ContainsKey(character))
                    {
                        if (expectingNumber)
                        {
                            Console.WriteLine("Błąd: brakuje liczby.");
                            return;
                        }

                        // Porównanie priorytetów operatorów
                        while (operators.Count > 0 &&
                               (precedence[operators.Peek()[0]] > precedence[character] ||
                               (precedence[operators.Peek()[0]] == precedence[character] &&
                                character != '^')))
                        {
                            output.Add(operators.Pop());
                        }

                        operators.Push(character.ToString());
                        expectingNumber = true;
                    }
                    else
                    {
                        Console.WriteLine($"Błąd: niedozwolony znak '{character}'.");
                        return;
                    }
                }
            }

            // Dodanie ostatniej liczby z bufora
            if (!string.IsNullOrEmpty(number))
            {
                output.Add(number);
                number = "";
                expectingNumber = false;
            }

            // Sprawdzenie, czy wyrażenie jest kompletne
            if (expectingNumber)
            {
                Console.WriteLine("Błąd: niepełne wyrażenie.");
                return;
            }

            // Opróżnienie stosu operatorów
            while (operators.Count != 0)
            {
                output.Add(operators.Pop());
            }

            Console.WriteLine();
            Console.WriteLine($"Przygotowana funkcja: {expression}");
            Console.WriteLine($"Sparsowana funkcja (ONP): {string.Join(" ", output)}");


            Stack<double> values = new Stack<double>();

            foreach (string token in output)
            {
                // Jeżeli element jest liczbą, dodaj go na stos
                if (double.TryParse(token, out double value))
                {
                    values.Push(value);
                }
                else
                {
                    if (values.Count < 2)
                    {
                        Console.WriteLine("Błąd: niepoprawne wyrażenie.");
                        return;
                    }

                    // Pobranie liczb ze stosu
                    double b = values.Pop();
                    double a = values.Pop();

                    double result = 0;

                    switch (token)
                    {
                        case "+":
                            result = a + b;
                            break;

                        case "-":
                            result = a - b;
                            break;

                        case "*":
                            result = a * b;
                            break;

                        case "/":
                            if (b == 0)
                            {
                                Console.WriteLine("Błąd: dzielenie przez zero.");
                                return;
                            }

                            result = a / b;
                            break;

                        case "^":
                            result = Math.Pow(a, b);
                            break;

                        default:
                            Console.WriteLine("Błąd: nieznany operator.");
                            return;
                    }

                    // Dodanie wyniku działania na stos
                    values.Push(result);
                }
            }


            // Na stosie powinna pozostać dokładnie jedna liczba
            if (values.Count == 1)
            {
                double y = values.Pop();

                Console.WriteLine();
                Console.WriteLine($"Wartość funkcji dla x = {xValue}:");
                Console.WriteLine($"y = {y}");
            }
            else
            {
                Console.WriteLine("Błąd: niepoprawne wyrażenie.");
            }
        }
    }
}
