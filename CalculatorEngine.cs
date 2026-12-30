using System.Globalization;

public static class CalculatorEngine
{
    public static List<string> Solve(string expression)
    {
        List<string> tokens = Tokenize(expression);
        int index = 0;

        ExpressionNode tree = ParseExpression(tokens, ref index);

        if (index != tokens.Count)
        {
            throw new FormatException(
                $"Elemento inesperado: '{tokens[index]}'. " +
                "Escreva as multiplicações com *.");
        }

        List<string> steps = new List<string>();
        steps.Add(FormatExpression(tree));

        while (SolveOneStep(tree))
        {
            string step = FormatExpression(tree);

            if (step != steps[steps.Count - 1])
            {
                steps.Add(step);
            }
        }

        return steps;
    }

    // Separa números, operadores e parênteses.
    private static List<string> Tokenize(string expression)
    {
        List<string> tokens = new List<string>();
        int position = 0;

        while (position < expression.Length)
        {
            char symbol = expression[position];
            if (char.IsWhiteSpace(symbol))
            {
                position++;
                continue;
            }

            if ((symbol >= '0' && symbol <= '9') || symbol == '.' || symbol == ',')
            {
                int start = position;
                bool hasDecimal = false;
                while (position < expression.Length)
                {
                    char c = expression[position];
                    if (c >= '0' && c <= '9') { position++; continue; }
                    if ((c == '.' || c == ',') && !hasDecimal)
                    {
                        hasDecimal = true;
                        position++;
                        continue;
                    }
                    break;
                }
                if (position < expression.Length && (expression[position] == 'E' || expression[position] == 'e'))
                {
                    position++;
                    if (position < expression.Length && (expression[position] == '+' || expression[position] == '-'))
                        position++;
                    while (position < expression.Length && char.IsAsciiDigit(expression[position]))
                        position++;
                }
                tokens.Add(expression.Substring(start, position - start).Replace(',', '.'));
            }
            else if ("+-*/()".Contains(symbol))
            {
                tokens.Add(symbol.ToString());
                position++;
            }
            else
            {
                throw new FormatException(
                    $"Caractere não permitido: '{symbol}'. " +
                    "Use números, +, -, *, / e parênteses.");
            }
        }

        return tokens;
    }

    // Monta os nós de soma e subtração.
    private static ExpressionNode ParseExpression(List<string> tokens, ref int index)
    {
        ExpressionNode left = ParseTerm(tokens, ref index);

        while (index < tokens.Count
               && (tokens[index] == "+" || tokens[index] == "-"))
        {
            string operation = tokens[index];
            index++;

            ExpressionNode right = ParseTerm(tokens, ref index);

            left = new ExpressionNode(operation, left, right);
        }

        return left;
    }

    // Monta os nós de multiplicação e divisão.
    private static ExpressionNode ParseTerm(List<string> tokens, ref int index)
    {
        ExpressionNode left = ParseFactor(tokens, ref index);

        while (index < tokens.Count
               && (tokens[index] == "*" || tokens[index] == "/"))
        {
            string operation = tokens[index];
            index++;

            ExpressionNode right = ParseFactor(tokens, ref index);

            left = new ExpressionNode(operation, left, right);
        }

        return left;
    }

    // Lê um número ou um grupo entre parênteses.
    private static ExpressionNode ParseFactor(List<string> tokens, ref int index)
    {
        if (index >= tokens.Count)
        {
            throw new FormatException("Faltou um número na expressão.");
        }

        if (tokens[index] == "+" || tokens[index] == "-")
        {
            string sign = tokens[index++];
            ExpressionNode operand = ParseFactor(tokens, ref index);
            if (sign == "+") return operand;
            return new ExpressionNode("-", new ExpressionNode(0), operand);
        }

        if (tokens[index] == "(")
        {
            index++;

            ExpressionNode content = ParseExpression(tokens, ref index);

            if (index >= tokens.Count)
            {
                throw new FormatException("Faltou fechar um parêntese.");
            }

            if (tokens[index] != ")")
            {
                throw new FormatException(
                    $"Era esperado ')', mas apareceu '{tokens[index]}'. " +
                    "Verifique se faltou um operador.");
            }

            index++;

            return new ExpressionNode("()", content);
        }

        string token = tokens[index];

        if (!double.TryParse(
                token,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double number)
            || !double.IsFinite(number))
        {
            throw new FormatException(
                $"Era esperado um número, mas apareceu '{token}'.");
        }

        index++;

        return new ExpressionNode(number);
    }

    // Resolve apenas uma operação por chamada.
    // Visita os filhos antes de calcular o nó atual.
    private static bool SolveOneStep(ExpressionNode node)
    {
        if (node.Operator == "")
        {
            return false;
        }

        ExpressionNode left = node.Left
            ?? throw new FormatException("Operação sem lado esquerdo.");

        if (node.Operator == "()")
        {
            bool solved = SolveOneStep(left);

            if (left.Operator == "")
            {
                node.Value = left.Value;
                node.Operator = "";
                node.Left = null;
            }

            return solved;
        }

        ExpressionNode right = node.Right
            ?? throw new FormatException("Operação sem lado direito.");

        if (SolveOneStep(left))
        {
            return true;
        }

        if (SolveOneStep(right))
        {
            return true;
        }

        double result;

        if (node.Operator == "+")
        {
            result = left.Value + right.Value;
        }
        else if (node.Operator == "-")
        {
            result = left.Value - right.Value;
        }
        else if (node.Operator == "*")
        {
            result = left.Value * right.Value;
        }
        else
        {
            if (right.Value == 0)
            {
                throw new DivideByZeroException(
                    "Não é possível dividir por zero.");
            }

            result = left.Value / right.Value;
        }

        if (!double.IsFinite(result))
        {
            throw new ArithmeticException(
                "O resultado ultrapassou o limite numérico.");
        }

        // Substitui a operação pelo número calculado.
        node.Value = result;
        node.Operator = "";
        node.Left = null;
        node.Right = null;

        return true;
    }

    // Reconstrói o texto usando o estado atual da árvore.
    private static string FormatExpression(ExpressionNode node)
    {
        if (node.Operator == "")
        {
            return node.Value.ToString(CultureInfo.InvariantCulture);
        }

        ExpressionNode left = node.Left
            ?? throw new FormatException("Expressão incompleta.");

        if (node.Operator == "()")
        {
            // Parênteses em torno de um único número são dispensáveis.
            return left.Operator == ""
                ? FormatExpression(left)
                : $"({FormatExpression(left)})";
        }

        ExpressionNode right = node.Right
            ?? throw new FormatException("Expressão incompleta.");

        string leftText = FormatExpression(left);
        string rightText = FormatExpression(right);

        // Evita mostrar sequências confusas como 2--3.
        if (left.Operator == "" && left.Value < 0)
        {
            leftText = $"({leftText})";
        }

        if (right.Operator == "" && right.Value < 0)
        {
            rightText = $"({rightText})";
        }

        return leftText + node.Operator + rightText;
    }

    // Classes ficam depois de todo o código principal e dos métodos.
    class ExpressionNode
    {
        public double Value;
        public string Operator;
        public ExpressionNode? Left;
        public ExpressionNode? Right;

        public ExpressionNode(double value)
        {
            Value = value;
            Operator = "";
        }

        public ExpressionNode(
            string operation,
            ExpressionNode left,
            ExpressionNode? right = null)
        {
            Operator = operation;
            Left = left;
            Right = right;
        }
    }
}
