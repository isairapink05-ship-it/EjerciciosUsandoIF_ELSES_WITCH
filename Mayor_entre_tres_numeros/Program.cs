/* 9. Mayor entre tres números
Pide al usuario tres números y muestra el mayor de ellos.
*/
using System;

class MayorEntreTresNumeros
{
    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        double numero1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        double numero2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer número:");
        double numero3 = Convert.ToDouble(Console.ReadLine());

        double mayor = numero1;

        if (numero2 > mayor)
        {
            mayor = numero2;
        }

        if (numero3 > mayor)
        {
            mayor = numero3;
        }

        Console.WriteLine($"El número mayor es: {mayor}");
    }
}