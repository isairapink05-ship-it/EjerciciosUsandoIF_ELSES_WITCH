/* 8. Número mayor entre dos
Pide al usuario que ingrese dos números y determina cuál es el mayor o si son
iguales.
*/
using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        double numero1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        double numero2 = Convert.ToDouble(Console.ReadLine());

        if (numero1 > numero2)
        {
            Console.WriteLine($"El número mayor es: {numero1}");
        }
        else if (numero2 > numero1)
        {
            Console.WriteLine($"El número mayor es: {numero2}");
        }
        else
        {
            Console.WriteLine("Los números son iguales.");
        }
    }
}
