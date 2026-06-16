/*2. Número par o impar
Pide al usuario que ingrese un número entero y determina si es par o impar.
*/

using System;
class NumeroParImpar
{
    static void Main()
    {
        Console.Write("Ingrese un número entero: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        if (numero % 2 == 0)
        {
            Console.WriteLine("El número es par.");
        }
        else
        {
            Console.WriteLine("El número es impar.");
        }
    }
}
