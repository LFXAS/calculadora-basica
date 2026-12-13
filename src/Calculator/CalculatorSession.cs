using System.Globalization;

namespace Calculator;

public enum Operation { Add, Subtract, Multiply, Divide }

public sealed class CalculatorSession(CultureInfo culture)
{
    private readonly List<string> history = [];
    public IReadOnlyList<string> History => history.AsReadOnly();

    public (bool Success, string Display) Calculate(string? left, string? right, Operation operation)
    {
        const NumberStyles input = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite
            | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!decimal.TryParse(left, input, culture, out var a) ||
            !decimal.TryParse(right, input, culture, out var b))
            return (false, $"Ingresa dos números. Usa «{culture.NumberFormat.NumberDecimalSeparator}» como separador decimal.");

        if (operation == Operation.Divide && b == 0)
            return (false, "No se puede dividir entre cero.");

        try
        {
            var (value, symbol) = operation switch
            {
                Operation.Add => (a + b, "+"),
                Operation.Subtract => (a - b, "−"),
                Operation.Multiply => (a * b, "×"),
                Operation.Divide => (a / b, "÷"),
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };
            string display = value.ToString("0.############################",culture);
            history.Insert(0, $"{a.ToString(culture)} {symbol} {b.ToString(culture)} = {display}");
            return (true, display);
        }
        catch (OverflowException)
        {
            return (false, "El resultado supera el rango de números admitido.");
        }
    }
}
