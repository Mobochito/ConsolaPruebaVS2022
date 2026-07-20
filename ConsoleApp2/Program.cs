// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ingrese un numero:");
int numero = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Ingrese otro numero:");
int numero2 = Convert.ToInt32(Console.ReadLine());
var calculator = new ConsoleApp2.Calculator();
int resultado = calculator.sum(numero, numero2);
Console.WriteLine($"El resultado de la suma es: {resultado}");
