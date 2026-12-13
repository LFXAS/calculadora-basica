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
        Title = "Calculadora básica · Sprint 03";
        Width = 390;
        Height = 580;
        MinWidth = 320;
        MinHeight = 440;
        AutomationProperties.SetName(display, "Resultado");
        AutomationProperties.SetName(history, "Historial de operaciones");

        var keypad = new StackPanel { Spacing = 6 };
        keypad.Children.Add(Row(Key("C","Limpiar",session.Clear), Key("⌫","Borrar una cifra",session.Backspace),
            Key("%","Porcentaje",session.Percent), Key("÷","Dividir",()=>session.Select(Operation.Divide))));
        keypad.Children.Add(Row(Digit('7'),Digit('8'),Digit('9'),Key("×","Multiplicar",()=>session.Select(Operation.Multiply))));
        keypad.Children.Add(Row(Digit('4'),Digit('5'),Digit('6'),Key("−","Restar",()=>session.Select(Operation.Subtract))));
        keypad.Children.Add(Row(Digit('1'),Digit('2'),Digit('3'),Key("+","Sumar",()=>session.Select(Operation.Add))));
        keypad.Children.Add(Row(Key("±","Cambiar signo",session.ToggleSign), Digit('0'),
            Key(session.DecimalSeparator,"Separador decimal",session.DecimalPoint),Key("=", "Calcular",()=>session.Evaluate(),true)));
        keypad.Children.Add(Row(Key("√","Raíz cuadrada",session.SquareRoot)));

        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(18),
                Spacing = 12,
                Children =
                {
                    new TextBlock { Text = "Calculadora", FontSize = 22, FontWeight = FontWeight.SemiBold },
                    new Border { CornerRadius = new CornerRadius(10), Padding = new Thickness(12),
                        Background = Brush.Parse("#142630"),
                        Child = new StackPanel { Spacing = 3, Children = { expression, display } } },
                    message, keypad,
                    new Expander { Header = "Historial", Content = history }
                }
            }
        };
        display.Foreground = Brush.Parse("#E8FCF6");
        expression.Foreground = Brush.Parse("#A9D9CB");
        Refresh();
    }

    private Button Digit(char value) => Key(value.ToString(),value.ToString(),()=>session.Digit(value));

    private Button Key(string text,string label,Action command,bool primary=false)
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
        if (primary)
        {
            button.Background = Brush.Parse("#86DFC7");
            button.Foreground = Brush.Parse("#0E2926");
        }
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
