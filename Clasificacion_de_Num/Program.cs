/* 12. Clasificación de números
Pide al usuario tres números y determina si son todos positivos, todos negativos,
mixtos o si hay ceros */

using System;
class ClasificacionDeNumeros
{
    static void Main()
    {
        Console.Write("Ingrese el primer número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese el tercer número: ");
        double num3 = Convert.ToDouble(Console.ReadLine());

        if (num1 > 0 && num2 > 0 && num3 > 0)
        {
            Console.WriteLine("Todos los números son positivos.");
        }
        else if (num1 < 0 && num2 < 0 && num3 < 0)
        {
            Console.WriteLine("Todos los números son negativos.");
        }
        else if (num1 == 0 || num2 == 0 || num3 == 0)
        {
            Console.WriteLine("Hay al menos un número cero.");
        }
        else
        {
            Console.WriteLine("Los números son mixtos.");
        }
    }
}
