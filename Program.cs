// Muestra el mensaje en la consola

try {
Console.WriteLine("Ingrese el primer numero");
Double n1 = Double.Parse(Console.ReadLine() ?? "0");

Console.WriteLine("Ingrese el segundo numero");
Double n2 = Double.Parse(Console.ReadLine() ?? "0");

double division = n1/n2;

Console.WriteLine($"la division de {n1} / {n2} es: {division}");

}

catch (Exception ex)
{
    Console.WriteLine("Ocurrio un error: " + ex.Message); //Muestra el mensaje de error si ocurre una excepcion
}