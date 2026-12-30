using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CalcCSharp.Visual;

public sealed class AuxiliaryPanel : Window
{
    private readonly TextBox solution = new()
    {
        IsReadOnly = true,
        TextWrapping = TextWrapping.Wrap,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        FontFamily = new FontFamily("Consolas"),
        FontSize = 19,
        Background = Brushes.Transparent,
        Foreground = Brushes.Gainsboro,
        BorderThickness = new Thickness(0),
        Padding = new Thickness(16)
    };

    public AuxiliaryPanel()
    {
        Title = "Resolução passo a passo";
        Width = 330; Height = 500;
        ResizeMode = ResizeMode.CanMinimize;
        WindowStyle = WindowStyle.SingleBorderWindow;
        ShowInTaskbar = false;
        Background = new SolidColorBrush(Color.FromRgb(32, 32, 32));
        Foreground = Brushes.White;
        Content = solution;
        WindowTheme.Apply(this);
    }

    public void Update(IReadOnlyList<string> steps)
    {
        solution.Text = steps.Count < 2
            ? "O passo a passo aparecerá aqui quando houver uma conta válida."
            : string.Join(Environment.NewLine + "= ", steps).Replace('.', ',');
    }
}
