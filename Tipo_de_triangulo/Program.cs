/* 17. Tipo de triángulo
Pide tres longitudes y determina si el triángulo es equilátero, isósceles o escaleno.
*/

using System;
class TipoDeTriangulo
{
    static void Main()
    {
        Console.Write("Ingrese la longitud del primer lado: ");
        double lado1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la longitud del segundo lado: ");
        double lado2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la longitud del tercer lado: ");
        double lado3 = Convert.ToDouble(Console.ReadLine());

        string tipoTriangulo = DeterminarTipoDeTriangulo(lado1, lado2, lado3);
        Console.WriteLine($"El triángulo es: {tipoTriangulo}");
    }

    static string DeterminarTipoDeTriangulo(double lado1, double lado2, double lado3)
    {
        if (lado1 == lado2 && lado2 == lado3)
        {
            return "Equilátero";
        }
        else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
        {
            return "Isósceles";
        }
        else
        {
            return "Escaleno";
        }
    }
}
