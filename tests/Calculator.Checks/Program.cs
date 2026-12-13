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
Console.WriteLine("10 comprobaciones correctas.");

static void Require(bool condition,string name)
{
    if (!condition) throw new InvalidOperationException($"Falló: {name}");
}
