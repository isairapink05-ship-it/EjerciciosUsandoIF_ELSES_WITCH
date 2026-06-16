/* 4. Múltiplo de 5
Escribe un programa que pida un número y determine si es múltiplo de 5. */

using System;
class MultiploDe5
{
    static void Main()
    {
        Console.Write("Ingrese un número: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero % 5 == 0)
        {
            Console.WriteLine($"{numero} es múltiplo de 5.");
        }
        else
        {
            Console.WriteLine($"{numero} no es múltiplo de 5.");
        }
    }
}
