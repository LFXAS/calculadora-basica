using System;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Calculadora.Desktop;

AppBuilder.Configure<CalculatorApp>()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions())
    .SetupWithoutStarting();

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");
var window = new MainWindow();
window.Show();
Dispatcher.UIThread.RunJobs();

try
{
    var controls = window.GetLogicalDescendants().OfType<Control>().ToArray();
    var display = controls.OfType<TextBlock>()
        .Single(control => AutomationProperties.GetName(control) == "Resultado");
    var history = controls.OfType<ListBox>().Single();
    var theme = controls.OfType<ComboBox>().SingleOrDefault()
        ?? throw new InvalidOperationException("El selector de tema no existe.");

    Require(theme.SelectedIndex == 0 && theme.ItemCount == 2,
        "Dos temas con la apariencia actual seleccionada");

    string Colors() => string.Join("|", controls.Select(control => control switch
    {
        Border border => border.Background?.ToString(),
        TextBlock block => block.Foreground?.ToString(),
        Button button => button.Background?.ToString(),
        _ => null
    }).Prepend(window.Background?.ToString()));

    void Click(string key)
    {
        controls.OfType<Button>().Single(button => (string?)button.Content == key)
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    string[] History() => history.Items.Cast<object>().Select(item => item.ToString()!).ToArray();

    void Select(int index)
    {
        theme.SelectedIndex = index;
        Dispatcher.UIThread.RunJobs();
    }

    var original = Colors();
    Click("2");
    Click(",");
    Click("5");
    Click("+");
    Click("1");
    Click("=");
    Require(display.Text == "3,5" && History().Length == 1,
        "Cálculo decimal e historial antes del cambio");

    var previous = History();
    Click("C");
    Click("4");
    Click("+");
    Select(1);
    Require(Colors() != original && History().SequenceEqual(previous),
        "Cambio de colores e historial conservado");

    Click("2");
    Click("=");
    Require(display.Text == "6" && History().Length == 2,
        "La operación iniciada continúa tras cambiar de tema");

    Click("C");
    Click("8");
    Click("÷");
    Click("0");
    Click("=");
    var error = controls.OfType<TextBlock>().Single(control => control.IsVisible &&
        (control.Text?.Contains("cero", StringComparison.OrdinalIgnoreCase) ?? false));
    var historyAfterError = History();
    var errorText = error.Text;
    Select(0);
    Require(Colors() == original && error.IsVisible && error.Text == errorText
        && History().SequenceEqual(historyAfterError),
        "Restauración de paleta, error e historial de la sesión");

    var reopened = new MainWindow();
    try
    {
        Require(reopened.GetLogicalDescendants().OfType<ComboBox>().Single().SelectedIndex == 0,
            "La ventana nueva abre con el tema predeterminado");
    }
    finally
    {
        reopened.Close();
    }

    Console.WriteLine("6 comprobaciones de interfaz correctas.");
}
finally
{
    window.Close();
}

static void Require(bool condition, string description)
{
    if (!condition)
        throw new InvalidOperationException("Falló: " + description);
}
