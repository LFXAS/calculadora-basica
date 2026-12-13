using System.Globalization;
using Calculator;

var session = new CalculatorSession(CultureInfo.InvariantCulture);
var cases = new (string Left, string Right, Operation Operation, string Expected)[]
{
    ("2", "3", Operation.Add, "5"),
    ("2", "3", Operation.Subtract, "-1"),
    ("2", "3", Operation.Multiply, "6"),
    ("7", "2", Operation.Divide, "3.5"),
    ("1.2", "0.3", Operation.Add, "1.5")
};
foreach (var check in cases)
{
    var result = session.Calculate(check.Left, check.Right, check.Operation);
    Require(result.Success && result.Display == check.Expected, check.Operation.ToString());
}
Require(!session.Calculate("3","0",Operation.Divide).Success,"División por cero");
Require(!session.Calculate("texto","2",Operation.Add).Success,"Entrada inválida");
Require(!session.Calculate(decimal.MaxValue.ToString(CultureInfo.InvariantCulture),"2",Operation.Multiply).Success,
    "Desbordamiento");
Require(session.History.Count==cases.Length && session.History[0].EndsWith("= 1.5"),"Historial de la sesión");
var comma = new CalculatorSession(CultureInfo.GetCultureInfo("es-ES")).Calculate("1,2","0,3",Operation.Add);
Require(comma.Success && comma.Display=="1,5","Separador decimal regional");

var keypad = new KeypadSession(CultureInfo.GetCultureInfo("es-ES"));
keypad.Digit('2'); keypad.DecimalPoint(); keypad.Digit('5');
keypad.Select(Operation.Add); keypad.Digit('1');
Require(keypad.Evaluate() && keypad.Display=="3,5","Teclado y decimales");
keypad.Clear(); keypad.Digit('2'); keypad.Digit('0'); keypad.Digit('0');
keypad.Select(Operation.Add); keypad.Digit('1'); keypad.Digit('0'); keypad.Percent();
Require(keypad.Evaluate() && keypad.Display=="220","Porcentaje relativo");
keypad.Clear(); keypad.Digit('9'); keypad.SquareRoot();
Require(keypad.Display=="3","Raíz cuadrada con teclado");
keypad.Clear(); keypad.Digit('8'); keypad.ToggleSign(); keypad.SquareRoot();
Require(keypad.Message.Length>0,"Error de raíz negativa");
keypad.Clear(); keypad.Digit('1'); keypad.Digit('2'); keypad.Backspace();
Require(keypad.Display=="1","Borrar");
keypad.Select(Operation.Divide); keypad.Digit('0');
Require(!keypad.Evaluate() && keypad.Message.Length>0,"División por cero desde el teclado");
keypad.Clear();
Require(keypad.Display=="0" && keypad.History.Count==2,"Limpiar conserva el historial");
Console.WriteLine("17 comprobaciones correctas.");


static void Require(bool condition,string name)
{
    if (!condition) throw new InvalidOperationException($"Falló: {name}");
}
