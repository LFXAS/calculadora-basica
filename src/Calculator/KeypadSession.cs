using System.Globalization;

namespace Calculator;

public sealed class KeypadSession(CultureInfo culture)
{
    private readonly CalculatorSession calculator = new(culture);
    private string? left;
    private Operation? pending;
    private bool replace = true;

    public string Display { get; private set; } = "0";
    public string Message { get; private set; } = "";
    public string DecimalSeparator => culture.NumberFormat.NumberDecimalSeparator;
    public IReadOnlyList<string> History => calculator.History;
    public string Expression => pending is { } operation ? $"{left} {Symbol(operation)}" : "";

    public void Digit(char value)
    {
        if (value is < '0' or > '9')
            throw new ArgumentOutOfRangeException(nameof(value));
        PrepareEntry();
        if (Display.Length < 26)
            Display = Display == "0" ? value.ToString() : Display + value;
    }

    public void DecimalPoint()
    {
        PrepareEntry();
        if (!Display.Contains(DecimalSeparator, StringComparison.Ordinal))
            Display += DecimalSeparator;
    }

    public void Backspace()
    {
        if (replace)
            return;
        string shortened = Display.EndsWith(DecimalSeparator, StringComparison.Ordinal)
            ? Display[..^DecimalSeparator.Length] : Display[..^1];
        Display = shortened is "" or "-" ? "0" : shortened;
    }

    public void Clear()
    {
        Message = "";
        Display = "0";
        left = null;
        pending = null;
        replace = true;
    }

    public void ToggleSign()
    {
        if (Display != "0")
            Display = Display.StartsWith('-') ? Display[1..] : "-" + Display;
        Message = "";
    }

    public void Select(Operation operation)
    {
        if (pending is not null && !replace && !Evaluate())
            return;
        left = Display;
        pending = operation;
        replace = true;
        Message = "";
    }

    public bool Evaluate()
    {
        if (pending is not { } operation)
            return true;
        var result = calculator.Calculate(left, Display, operation);
        Message = result.Success ? "" : result.Display;
        if (!result.Success)
            return false;
        Display = result.Display;
        left = null;
        pending = null;
        replace = true;
        return true;
    }

    public void Percent()
    {
        if (!TryRead(Display, out decimal value))
            return;
        if (pending is Operation.Add or Operation.Subtract && TryRead(left, out decimal basis))
        {
            try { value = basis * (value / 100); }
            catch (OverflowException)
            {
                Message = "El resultado supera el rango de números admitido.";
                return;
            }
        }
        else
            value /= 100;
        SetUnary(value);
    }

    public void SquareRoot()
    {
        if (!TryRead(Display, out decimal value))
            return;
        if (value < 0)
        {
            Message = "La raíz cuadrada requiere un número no negativo.";
            return;
        }
        SetUnary((decimal)Math.Sqrt((double)value));
    }

    private void PrepareEntry()
    {
        if (replace)
            Display = "0";
        replace = false;
        Message = "";
    }

    private void SetUnary(decimal value)
    {
        Display = value.ToString("0.############################",culture);
        Message = "";
        replace = pending is null;
    }

    private bool TryRead(string? text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.Number, culture, out value);

    private static string Symbol(Operation operation) => operation switch
    {
        Operation.Add => "+",
        Operation.Subtract => "−",
        Operation.Multiply => "×",
        Operation.Divide => "÷",
        _ => throw new ArgumentOutOfRangeException(nameof(operation))
    };
}
