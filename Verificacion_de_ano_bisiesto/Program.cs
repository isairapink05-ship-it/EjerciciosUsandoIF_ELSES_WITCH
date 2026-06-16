/* 13. Verificación de año bisiesto
Solicita al usuario un año y determina si es bisiesto o no. (Es bisiesto si es divisible
por 4, pero no por 100, salvo que también sea divisible por 400). */

using System;

class VerificacionAñoBisiesto
{
    static void Main()
    {
        Console.Write("Ingrese un año: ");
        int año = int.Parse(Console.ReadLine());

        if ((año % 4 == 0 && año % 100 != 0) || (año % 400 == 0))
        {
            Console.WriteLine($"{año} es un año bisiesto.");
        }
        else
        {
            Console.WriteLine($"{año} no es un año bisiesto.");
        }
    }
}
