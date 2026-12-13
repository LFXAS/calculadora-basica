using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Calculator;

namespace Calculadora.Desktop;

public sealed class MainWindow : Window
{
    private readonly CalculatorSession session = new(CultureInfo.CurrentCulture);
    private readonly TextBox left = new() { PlaceholderText = "Primer número" };
    private readonly TextBox right = new() { PlaceholderText = "Segundo número" };
    private readonly TextBlock result = new() { FontSize = 26, TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock message = new() { TextWrapping = TextWrapping.Wrap };
    private readonly ListBox history = new() { MinHeight = 130, MaxHeight = 280 };

    public MainWindow()
    {
        Title = "Calculadora básica";
        Width = 460;
        Height = 500;
        MinWidth = 340;
        MinHeight = 360;
        AutomationProperties.SetName(left,"Primer número");
        AutomationProperties.SetName(right,"Segundo número");
        AutomationProperties.SetName(history,"Historial de operaciones");
        var operations = new WrapPanel { Orientation = Orientation.Horizontal };
        AddOperation(operations,"Sumar",Operation.Add);
        AddOperation(operations,"Restar",Operation.Subtract);
        AddOperation(operations,"Multiplicar",Operation.Multiply);
        AddOperation(operations,"Dividir",Operation.Divide);

        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(24),
                Spacing = 12,
                Children =
                {
                    new TextBlock { Text = "Calculadora básica", FontSize = 24, FontWeight = FontWeight.SemiBold },
                    left, right, operations, result, message,
                    new TextBlock { Text = "Historial de operaciones", FontWeight = FontWeight.SemiBold },
                    history
                }
            }
        };
    }

    private void AddOperation(Panel panel, string label, Operation operation)
    {
        var button = new Button { Content = label, Margin = new Thickness(0,0,8,8) };
        button.Click += (_,_) =>
        {
            var (success,display) = session.Calculate(left.Text,right.Text,operation);
            result.Text = success ? display : "";
            message.Text = success ? "" : display;
            if (success) history.ItemsSource = session.History.ToArray();
        };
        panel.Children.Add(button);
    }
}
