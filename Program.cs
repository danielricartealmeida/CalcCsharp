Console.WriteLine("Iniciando calculadora...");
Thread.Sleep(2000);

Console.WriteLine("Calculadora iniciada, acessando menu");
Thread.Sleep(2000);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Calculadora ===");
    Console.WriteLine("Digite 1 para SOMAR");
    Console.WriteLine("Digite 2 para SUBTRAIR");
    Console.WriteLine("Digite 3 para MULTIPLICAR");
    Console.WriteLine("Digite 4 para DIVIDIR");
    Console.WriteLine("Digite 5 para POTENCIAÇÃO");
    Console.WriteLine("Digite 6 para RAIZ QUADRADA");
    Console.WriteLine("Digite 7 para LOGARITMO");
    Console.WriteLine("Digite 8 para EXPRESSÃO MATEMÁTICA");
    Console.WriteLine("Digite 0 para SAIR");

    string? input = Console.ReadLine();

    if (input is null || input == "0")
    {
        break;
    }

    if (input == "8")
    {
        Console.Write("Digite a expressão matemática: ");
        string expression = Console.ReadLine() ?? "";

        try
        {
            List<string> steps = CalculatorEngine.Solve(expression);

            Console.WriteLine();
            Console.WriteLine("Resolução:");

            for (int i = 0; i < steps.Count; i++)
            {
                Console.WriteLine(i == 0 ? steps[i] : $"= {steps[i]}");
            }
        }
        catch (FormatException error)
        {
            Console.WriteLine($"Expressão inválida: {error.Message}");
        }
        catch (DivideByZeroException error)
        {
            Console.WriteLine(error.Message);
        }
        catch (ArithmeticException error)
        {
            Console.WriteLine(error.Message);
        }

        continue;
    }

    if (input != "1" && input != "2" && input != "3"
        && input != "4" && input != "5"
        && input != "6" && input != "7")
    {
        Console.WriteLine("Opção inválida.");
        continue;
    }

    // As opções 1 a 5 usam dois números.
    // Raiz e logaritmo usam apenas um.
    string prompt = input == "5"
        ? "Digite a base: "
        : input == "6" || input == "7"
            ? "Digite o número: "
            : "Digite o primeiro número: ";

    Console.Write(prompt);

    if (!double.TryParse(Console.ReadLine(), out double firstNumber)
        || !double.IsFinite(firstNumber))
    {
        Console.WriteLine("Número inválido.");
        continue;
    }

    double secondNumber = 0;

    if (input != "6" && input != "7")
    {
        Console.Write(input == "5"
            ? "Digite o expoente: "
            : "Digite o segundo número: ");

        if (!double.TryParse(Console.ReadLine(), out secondNumber)
            || !double.IsFinite(secondNumber))
        {
            Console.WriteLine("Segundo número inválido.");
            continue;
        }
    }

    double result;

    if (input == "1")
    {
        result = firstNumber + secondNumber;
    }

    else if (input == "2")
    {
        result = firstNumber - secondNumber;
    }

    else if (input == "3")
    {
        result = firstNumber * secondNumber;
    }

    else if (input == "4")
    {
        if (secondNumber == 0)
        {
            Console.WriteLine("Não é possível dividir por zero.");
            continue;
        }

        result = firstNumber / secondNumber;
    }

    else if (input == "5")
    {
        result = Math.Pow(firstNumber, secondNumber);
    }

    else if (input == "6")
    {
        if (firstNumber < 0)
        {
            Console.WriteLine(
                "Não existe raiz quadrada real de número negativo.");
            continue;
        }

        result = Math.Sqrt(firstNumber);
    }

    else
    {
        if (firstNumber <= 0)
        {
            Console.WriteLine(
                "O número do logaritmo deve ser maior que zero.");
            continue;
        }

        result = Math.Log10(firstNumber);
    }

    if (!double.IsFinite(result))
    {
        Console.WriteLine(
            "O cálculo não produziu um resultado real finito.");
        continue;
    }

    Console.WriteLine($"Resultado: {result}");
}

Console.WriteLine("Calculadora encerrada.");