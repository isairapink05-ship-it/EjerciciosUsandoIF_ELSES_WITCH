/*5. Descuento por edad
Un cine ofrece un descuento del 50% a personas mayores de 60 años. Solicita la
edad del usuario y determina si aplica para el descuento. */

using System;
class DescuentoPorEdad
{
    static void Main()
    {
        Console.Write("Ingrese su edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad > 60)
        {
            Console.WriteLine("¡Felicidades! Usted tiene derecho a un descuento del 50%.");
        }
        else
        {
            Console.WriteLine("Lo siento, no tiene derecho al descuento.");
        }
    }
}