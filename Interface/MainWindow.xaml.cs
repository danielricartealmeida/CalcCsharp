using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media.Animation;

namespace CalcCSharp.Visual;

public partial class MainWindow : Window
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private List<string> steps = new();
    private bool isPanelOpen;
    private bool isNotificationVisible;
    private int notificationVersion;
    private string pendingOperation = "";
    private double accumulator;
    private bool isNewNumber = true;
    private bool isResultDisplayed;
    private bool isInternalChange;
    private bool isOperandTransformed;
    private bool isExpressionMode;
    private string lastOperation = "";
    private double lastOperand;
    private readonly DispatcherTimer previewTimer = new() { Interval = TimeSpan.FromMilliseconds(400) };

    public MainWindow()
    {
        InitializeComponent();
        WindowTheme.Apply(this);
        previewTimer.Tick += (_, _) => { previewTimer.Stop(); UpdatePreview(); };
        Closed += (_, _) => previewTimer.Stop();
        Loaded += (_, _) => { InputDisplay.Focus(); InputDisplay.SelectAll(); };
    }

    private static string FormatNumber(double n) => n.ToString("G17", Invariant);
    private static string FormatDisplay(string text) => text.Replace('.', ',');
    private static string Normalize(string text) => text.Replace(',', '.')
        .Replace('×', '*').Replace('÷', '/').Replace('−', '-');

    private double Evaluate(string expression)
    {
        var solutionSteps = CalculatorEngine.Solve(Normalize(expression));
        return double.Parse(solutionSteps[solutionSteps.Count - 1], NumberStyles.Float, Invariant);
    }

    private void SetDisplay(string text)
    {
        isInternalChange = true;
        InputDisplay.Text = FormatDisplay(text);
        InputDisplay.CaretIndex = InputDisplay.Text.Length;
        isInternalChange = false;
        ErrorText.Text = "";
    }

    private void InputDisplay_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (isInternalChange || ErrorText is null || StepsNotification is null || StepsText is null) return;
        ClearSteps();
        isExpressionMode = true;
        isResultDisplayed = false;
        isNewNumber = false;
        pendingOperation = "";
        ExpressionSummary.Text = "";
        ErrorText.Text = "";
        previewTimer.Stop();
        previewTimer.Start();
    }

    private bool IsCompoundExpression(string text)
        => Regex.Matches(Normalize(text), @"[+*/-]").Count > 1
           || text.Contains('(');

    private void UpdatePreview()
    {
        if (!IsCompoundExpression(InputDisplay.Text) || isResultDisplayed) return;
        try
        {
            steps = CalculatorEngine.Solve(Normalize(InputDisplay.Text));
            MakeStepsAvailable();
        }
        catch (FormatException) { }
        catch (ArithmeticException) { }
    }

    private void EnterDigit(string text)
    {
        if (isExpressionMode && !isResultDisplayed)
        {
            InsertIntoExpression(text);
            return;
        }
        ClearSteps();
        if (isNewNumber || isResultDisplayed || InputDisplay.Text == "0")
        {
            SetDisplay(text == "," ? "0," : text);
            isNewNumber = false;
            isResultDisplayed = false;
        }
        else
        {
            int pos = InputDisplay.SelectionStart;
            if (text == "," && InputDisplay.SelectionLength == 0)
            {
                var segment = Regex.Match(InputDisplay.Text[..pos], @"[0-9.,]*$").Value;
                if (segment.Contains(',') || segment.Contains('.')) return;
            }
            string current = InputDisplay.Text.Remove(pos, InputDisplay.SelectionLength).Insert(pos, text);
            SetDisplay(current);
            InputDisplay.CaretIndex = pos + text.Length;
        }
        InputDisplay.Focus();
    }

    private void KeypadButton_Click(object sender, RoutedEventArgs e)
    {
        string key = ((Button)sender).Tag?.ToString() ?? "";
        Execute(() =>
        {
            switch (key)
            {
                case "C": Clear(); break;
                case "CE":
                    ClearSteps(); SetDisplay("0"); isExpressionMode = false; isNewNumber = true; isResultDisplayed = false; break;
                case "back": Backspace(); break;
                case "(": case ")": EnterParenthesis(key); break;
                case "=": Calculate(); break;
                case "+": case "-": case "*": case "/": SelectOperator(key); break;
                case "sign": ApplyFunction("sign"); break;
                case "%": case "square": case "sqrt": case "inverse": ApplyFunction(key); break;
                default: EnterDigit(key); break;
            }
        });
    }

    private void SelectOperator(string op)
    {
        if (isExpressionMode && !isResultDisplayed)
        {
            InsertIntoExpression(op);
            return;
        }
        if (pendingOperation != "" && (!isNewNumber || isOperandTransformed)) Calculate();
        accumulator = Evaluate(InputDisplay.Text);
        ClearSteps();
        pendingOperation = op;
        ExpressionSummary.Text = FormatDisplay(FormatNumber(accumulator)) + " " + op.Replace("*", "×").Replace("/", "÷");
        isNewNumber = true;
        isResultDisplayed = false;
        lastOperation = "";
        isOperandTransformed = false;
    }

    private void Calculate()
    {
        string expression;
        if (pendingOperation != "")
        {
            lastOperand = Evaluate(InputDisplay.Text);
            lastOperation = pendingOperation;
            expression = "(" + FormatNumber(accumulator) + ")" + pendingOperation + "(" + FormatNumber(lastOperand) + ")";
            pendingOperation = "";
        }
        else if (isResultDisplayed && lastOperation != "")
            expression = "(" + Normalize(InputDisplay.Text) + ")" + lastOperation + "(" + FormatNumber(lastOperand) + ")";
        else if (isResultDisplayed) return;
        else
        {
            expression = Normalize(InputDisplay.Text);
            lastOperation = "";
        }

        var solution = CalculatorEngine.Solve(expression);
        double result = double.Parse(solution[solution.Count - 1], NumberStyles.Float, Invariant);
        steps = solution;
        ExpressionSummary.Text = FormatDisplay(expression) + " =";
        SetDisplay(FormatNumber(result));
        isResultDisplayed = true;
        isNewNumber = true;
        isExpressionMode = false;
        isOperandTransformed = false;
        MakeStepsAvailable();
    }

    private void ApplyFunction(string function)
    {
        double n = Evaluate(InputDisplay.Text);
        double r;
        string description;
        switch (function)
        {
            case "sign": r = -n; description = "−(" + FormatNumber(n) + ")"; break;
            case "square": r = n * n; description = "(" + FormatNumber(n) + ")²"; break;
            case "sqrt":
                if (n < 0) throw new ArithmeticException("Não existe raiz quadrada real de número negativo.");
                r = Math.Sqrt(n); description = "√(" + FormatNumber(n) + ")"; break;
            case "inverse":
                if (n == 0) throw new DivideByZeroException("Não é possível dividir por zero.");
                r = 1 / n; description = "1/(" + FormatNumber(n) + ")"; break;
            default:
                r = pendingOperation is "+" or "-" ? accumulator * n / 100 : n / 100;
                description = FormatNumber(n) + "%"; break;
        }
        if (!double.IsFinite(r)) throw new ArithmeticException("O resultado ultrapassou o limite numérico.");
        SetDisplay(FormatNumber(r));
        steps = new() { FormatDisplay(description), InputDisplay.Text };
        isNewNumber = true;
        isOperandTransformed = pendingOperation != "";
        isResultDisplayed = pendingOperation == "";
        if (pendingOperation == "")
        {
            ExpressionSummary.Text = FormatDisplay(description) + " =";
            lastOperation = "";
        }
        MakeStepsAvailable();
    }

    private void Backspace()
    {
        ClearSteps();
        if (isResultDisplayed) { Clear(); return; }
        int pos = InputDisplay.SelectionStart;
        string text = InputDisplay.Text;
        if (InputDisplay.SelectionLength > 0) text = text.Remove(pos, InputDisplay.SelectionLength);
        else if (pos > 0) { text = text.Remove(pos - 1, 1); pos--; }
        SetDisplay(text.Length == 0 ? "0" : text);
        InputDisplay.CaretIndex = Math.Min(pos, InputDisplay.Text.Length);
        isNewNumber = false;
    }

    private void Clear()
    {
        previewTimer.Stop();
        SetDisplay("0");
        pendingOperation = ""; lastOperation = "";
        accumulator = 0; isResultDisplayed = false; isNewNumber = true;
        isOperandTransformed = false;
        isExpressionMode = false;
        ExpressionSummary.Text = ""; ClearSteps();
    }

    private void Execute(Action action)
    {
        try { action(); }
        catch (FormatException ex) { ErrorText.Text = ex.Message; }
        catch (ArithmeticException ex) { ErrorText.Text = ex.Message; }
        InputDisplay.Focus();
    }

    private void InputDisplay_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { Execute(Calculate); e.Handled = true; }
        else if (e.Key == Key.Escape) { Clear(); e.Handled = true; }
        else if (e.Key == Key.F9) { Execute(() => ApplyFunction("sign")); e.Handled = true; }

    }

    private void EnableExpressionMode()
    {
        if (isExpressionMode && !isResultDisplayed) return;
        if (pendingOperation != "")
        {
            string right = isNewNumber && !isOperandTransformed ? "" : InputDisplay.Text;
            SetDisplay(FormatDisplay(FormatNumber(accumulator)) + pendingOperation + right);
        }
        else if (isNewNumber && !isResultDisplayed && InputDisplay.Text == "0")
            SetDisplay("");
        pendingOperation = "";
        lastOperation = "";
        isOperandTransformed = false;
        isNewNumber = false;
        isResultDisplayed = false;
        isExpressionMode = true;
        ExpressionSummary.Text = "";
    }

    private void EnterParenthesis(string symbol)
    {
        // A new opening group after a result starts a fresh expression.
        if (isResultDisplayed && symbol == "(")
        {
            Clear();
            SetDisplay("");
        }
        EnableExpressionMode();
        InsertIntoExpression(symbol);
    }

    private void InsertIntoExpression(string text)
    {
        int pos = InputDisplay.SelectionStart;
        string current = InputDisplay.Text.Remove(pos, InputDisplay.SelectionLength);
        string before = current[..pos];
        if (text == ")" && before.Count(c => c == '(') <= before.Count(c => c == ')'))
        {
            ErrorText.Text = "Abra um parêntese antes de fechá-lo.";
            return;
        }
        string prefix = before.TrimEnd();
        if (text == "(" && prefix.Length > 0
            && (char.IsAsciiDigit(prefix[^1]) || prefix[^1] == ')'))
            text = "*" + text;
        else if (text.Length > 0 && char.IsAsciiDigit(text[0])
                 && prefix.EndsWith(')'))
            text = "*" + text;

        ClearSteps();
        SetDisplay(current.Insert(pos, text));
        InputDisplay.CaretIndex = pos + text.Length;
        isNewNumber = false;
        isResultDisplayed = false;
        isExpressionMode = true;
        previewTimer.Stop();
        previewTimer.Start();
        InputDisplay.Focus();
    }

    private void InputDisplay_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (isMenuOpen)
        {
            e.Handled = true;
            return;
        }
        if (e.Text == "(" || e.Text == ")")
        {
            Execute(() => EnterParenthesis(e.Text));
            e.Handled = true;
            return;
        }
        if (e.Text.Length == 1 && "+-*/×÷−".Contains(e.Text[0]))
        {
            Execute(() =>
            {
                EnableExpressionMode();
                InsertIntoExpression(Normalize(e.Text));
            });
            e.Handled = true;
            return;
        }
        if (e.Text.All(c => char.IsAsciiDigit(c) || c is ',' or '.')
            && (pendingOperation != "" || isExpressionMode))
        {
            Execute(() => EnterDigit(e.Text.Replace('.', ',')));
            e.Handled = true;
            return;
        }
        if (isResultDisplayed || isNewNumber)
        {
            if (e.Text.All(c => char.IsDigit(c) || c is ',' or '.'))
            {
                SetDisplay(""); isResultDisplayed = false; isNewNumber = false;
            }
        }
    }

    private void StepsPanel_Click(object sender, RoutedEventArgs e) => ToggleStepsPanel();

    private void Pin_Click(object sender, RoutedEventArgs e)
    {
        Topmost = !Topmost;
        AnimatePin();

    }

    private void ClearSteps()
    {
        steps.Clear();
        UpdateNotification(false);
        StepsButton.ToolTip = "Resolução passo a passo (F2)";
        UpdateStepsPanel();
    }

    private void MakeStepsAvailable()
    {
        bool available = steps.Count > 1;
        UpdateNotification(available && !isPanelOpen);
        StepsButton.ToolTip = available
            ? "Passo a passo disponível — clique para abrir (F2)"
            : "Resolução passo a passo (F2)";
        UpdateStepsPanel();
    }

    private void ToggleStepsPanel()
    {
        CloseMenu(false);
        AnimateStepsIcon();
        if (isPanelOpen)
        {
            CloseStepsPanel();
            return;
        }
        previewTimer.Stop();
        if (!isResultDisplayed)
        {
            try { steps = CalculatorEngine.Solve(Normalize(InputDisplay.Text)); }
            catch (FormatException) { steps.Clear(); }
            catch (ArithmeticException) { steps.Clear(); }
        }
        isPanelOpen = true;
        UpdateStepsPanel();
        StepsBackdrop.Visibility = Visibility.Visible;
        StepsPanel.Visibility = Visibility.Visible;
        UpdateNotification(false);
        StepsButton.ToolTip = "Resolução passo a passo (F2)";
        double height = Math.Max(1, CalculatorLayout.RowDefinitions[4].ActualHeight
            + CalculatorLayout.RowDefinitions[5].ActualHeight);
        PanelOffset.BeginAnimation(
            System.Windows.Media.TranslateTransform.YProperty,
            new DoubleAnimation(height, 0, TimeSpan.FromMilliseconds(180))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            });
        StepsBackdrop.BeginAnimation(OpacityProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150)));
        StepsText.Focus();
    }

    private void CloseStepsPanel()
    {
        isPanelOpen = false;
        PanelOffset.BeginAnimation(
            System.Windows.Media.TranslateTransform.YProperty, null);
        StepsBackdrop.BeginAnimation(OpacityProperty, null);
        StepsBackdrop.Visibility = Visibility.Collapsed;
        StepsPanel.Visibility = Visibility.Collapsed;
        InputDisplay.Focus();
        InputDisplay.CaretIndex = InputDisplay.Text.Length;
    }

    private void CloseStepsPanel_Click(object sender, RoutedEventArgs e) => CloseStepsPanel();

    private void StepsBackdrop_Click(object sender, MouseButtonEventArgs e)
    {
        CloseStepsPanel();
        e.Handled = true;
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if ((e.Key == Key.M || (e.Key == Key.System && e.SystemKey == Key.M))
            && (Keyboard.Modifiers & ModifierKeys.Alt) != 0)
        {
            ToggleMenu();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && isMenuOpen)
        {
            CloseMenu();
            e.Handled = true;
        }
        else if (isMenuOpen && e.Key == Key.Enter)
        {
            CloseMenu();
            e.Handled = true;
        }
        else if (e.Key == Key.F2)
        {
            ToggleStepsPanel();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && isPanelOpen)
        {
            CloseStepsPanel();
            e.Handled = true;
        }
    }

    private static DoubleAnimationUsingKeyFrames CreateMotionAnimation(params (double ms, double value)[] keyframes)
    {
        var animation = new DoubleAnimationUsingKeyFrames();
        foreach (var keyframe in keyframes)
            animation.KeyFrames.Add(new EasingDoubleKeyFrame(
                keyframe.value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(keyframe.ms)),
                new QuadraticEase { EasingMode = EasingMode.EaseOut }));
        return animation;
    }

    private void AnimateStepsIcon()
    {
        if (!SystemParameters.ClientAreaAnimation) return;
        StepsIconScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty,
            CreateMotionAnimation((0, 1), (65, 0.62), (200, 1)));
        StepsIconScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty,
            CreateMotionAnimation((0, 1), (65, 0.82), (200, 1)));
    }

    private void AnimatePin()
    {
        var targetColor = Topmost ? System.Windows.Media.Color.FromRgb(76, 194, 255)
            : System.Windows.Media.Colors.White;
        PinButton.ToolTip = Topmost ? "Sempre visível: ativado" : "Sempre visível: desativado";
        if (!SystemParameters.ClientAreaAnimation)
        {
            PinColor.Color = targetColor;
            return;
        }
        PinColor.BeginAnimation(System.Windows.Media.SolidColorBrush.ColorProperty,
            new ColorAnimation(targetColor, TimeSpan.FromMilliseconds(150)));
        double direction = Topmost ? 1 : -1;
        PinOffset.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty,
            CreateMotionAnimation((0, 0), (80, 2 * direction), (220, 0)));
        PinOffset.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty,
            CreateMotionAnimation((0, 0), (80, -2 * direction), (220, 0)));
    }

    private void UpdateNotification(bool show)
    {
        if (isNotificationVisible == show) return;
        isNotificationVisible = show;
        int version = ++notificationVersion;
        if (!SystemParameters.ClientAreaAnimation)
        {
            StepsNotification.BeginAnimation(OpacityProperty, null);
            StepsNotification.Opacity = 1;
            StepsNotification.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            return;
        }
        if (show)
        {
            StepsNotification.Visibility = Visibility.Visible;
            StepsNotification.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
            NotificationScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty,
                CreateMotionAnimation((0, 0.25), (160, 1.15), (280, 1)));
            NotificationScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty,
                CreateMotionAnimation((0, 0.25), (160, 1.15), (280, 1)));
        }
        else
        {
            var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(100));
            fadeOut.Completed += (_, _) =>
            {
                if (version == notificationVersion && !isNotificationVisible)
                    StepsNotification.Visibility = Visibility.Collapsed;
            };
            StepsNotification.BeginAnimation(OpacityProperty, fadeOut);
        }
    }

    private void UpdateStepsPanel()
    {
        StepsText.Text = steps.Count < 2
            ? "Faça uma conta para ver a resolução aqui."
            : string.Join(Environment.NewLine + "= ", steps).Replace('.', ',');
    }
}
