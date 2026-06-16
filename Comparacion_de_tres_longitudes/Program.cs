/* 15. Comparación de tres longitudes
Solicita tres números que representan longitudes y determina si pueden formar un
triángulo (la suma de dos lados debe ser mayor que el tercero).
 */

using System;

class ComparacionDeTresLongitudes
{
    static void Main()
    {
        Console.WriteLine("Ingrese tres longitudes:");
        Console.Write("Longitud 1: ");
        double longitud1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Longitud 2: ");
        double longitud2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Longitud 3: ");
        double longitud3 = Convert.ToDouble(Console.ReadLine());

        if (EsTriangulo(longitud1, longitud2, longitud3))
        {
            Console.WriteLine("Las longitudes pueden formar un triángulo.");
        }
        else
        {
            Console.WriteLine("Las longitudes no pueden formar un triángulo.");
        }
    }

    static bool EsTriangulo(double a, double b, double c)
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }
}

