using System;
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
    private readonly KeypadSession session = new(CultureInfo.CurrentCulture);
    private readonly TextBlock display = new() { FontFamily = new FontFamily("monospace"), FontSize = 36,
        TextAlignment = TextAlignment.Right, TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock expression = new() { TextAlignment = TextAlignment.Right };
    private readonly TextBlock message = new() { TextWrapping = TextWrapping.Wrap };
    private readonly ListBox history = new() { MaxHeight = 180 };

    public MainWindow()
    {
        Title = "Calculadora básica · Sprint 04";
        Width = 390;
        Height = 580;
        MinWidth = 320;
        MinHeight = 440;
        AutomationProperties.SetName(display, "Resultado");
        AutomationProperties.SetName(history, "Historial de operaciones");

        var theme = new ComboBox
        {
            ItemsSource = new[] { "Actual", "Alternativo" },
            SelectedIndex = 0,
            MinWidth = 128
        };
        AutomationProperties.SetName(theme, "Tema");
        var screen = new Border
        {
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(12),
            Child = new StackPanel { Spacing = 3, Children = { expression, display } }
        };
        var equals = Key("=", "Calcular", () => session.Evaluate());

        void ApplyTheme()
        {
            bool alternative = theme.SelectedIndex == 1;
            screen.Background = Brush.Parse(alternative ? "#EEE9FF" : "#142630");
            display.Foreground = Brush.Parse(alternative ? "#241444" : "#E8FCF6");
            expression.Foreground = Brush.Parse(alternative ? "#543679" : "#A9D9CB");
            equals.Background = Brush.Parse(alternative ? "#53269B" : "#86DFC7");
            equals.Foreground = Brush.Parse(alternative ? "#FFFFFF" : "#0E2926");
        }

        ApplyTheme();
        theme.SelectionChanged += (_, _) => ApplyTheme();

        var keypad = new StackPanel { Spacing = 6 };
        keypad.Children.Add(Row(Key("C","Limpiar",session.Clear), Key("⌫","Borrar una cifra",session.Backspace),
            Key("%","Porcentaje",session.Percent), Key("÷","Dividir",()=>session.Select(Operation.Divide))));
        keypad.Children.Add(Row(Digit('7'),Digit('8'),Digit('9'),Key("×","Multiplicar",()=>session.Select(Operation.Multiply))));
        keypad.Children.Add(Row(Digit('4'),Digit('5'),Digit('6'),Key("−","Restar",()=>session.Select(Operation.Subtract))));
        keypad.Children.Add(Row(Digit('1'),Digit('2'),Digit('3'),Key("+","Sumar",()=>session.Select(Operation.Add))));
        keypad.Children.Add(Row(Key("±","Cambiar signo",session.ToggleSign), Digit('0'),
            Key(session.DecimalSeparator,"Separador decimal",session.DecimalPoint),equals));
        keypad.Children.Add(Row(Key("√","Raíz cuadrada",session.SquareRoot)));

        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(18),
                Spacing = 12,
                Children =
                {
                    new WrapPanel
                    {
                        Children =
                        {
                            new TextBlock { Text = "Calculadora", FontSize = 22, FontWeight = FontWeight.SemiBold,
                                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) },
                            new StackPanel
                            {
                                Orientation = Orientation.Horizontal,
                                Spacing = 8,
                                Children = { new TextBlock { Text = "Tema", VerticalAlignment = VerticalAlignment.Center }, theme }
                            }
                        }
                    },
                    screen,
                    message, keypad,
                    new Expander { Header = "Historial", Content = history }
                }
            }
        };
        Refresh();
    }

    private Button Digit(char value) => Key(value.ToString(),value.ToString(),()=>session.Digit(value));

    private Button Key(string text,string label,Action command)
    {
        var button = new Button
        {
            Content = text,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            FontSize = 19,
            MinHeight = 42,
            Margin = new Thickness(3,0,3,0)
        };
        AutomationProperties.SetName(button,label);
        button.Click += (_,_) => { command(); Refresh(); };
        return button;
    }

    private static Grid Row(params Button[] keys)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*,*") };
        for (int index = 0; index < keys.Length; index++)
        {
            Grid.SetColumn(keys[index],index);
            row.Children.Add(keys[index]);
        }
        return row;
    }

    private void Refresh()
    {
        display.Text = session.Display;
        expression.Text = session.Expression;
        message.Text = session.Message;
        message.IsVisible = session.Message.Length > 0;
        history.ItemsSource = session.History.ToArray();
    }
}
