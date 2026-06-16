/*1. Número positivo, negativo o cero
Escribe un programa que solicite un número al usuario y determine si es positivo,
negativo o cero.
*/

using System;
class NumeroPositivoNegativoCero
{
    static void Main()
    {
        Console.Write("Ingrese un número: ");
        double numero = Convert.ToDouble(Console.ReadLine());

        if (numero > 0)
        {
            Console.WriteLine("Es positivo.");
        }
        else if (numero < 0)
        {
            Console.WriteLine("Es negativo.");
        }
        else
        {
            Console.WriteLine("Es cero.");
        }
    }
}
