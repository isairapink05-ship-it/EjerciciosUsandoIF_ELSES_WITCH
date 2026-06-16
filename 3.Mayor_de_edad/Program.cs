/* 3. Mayor de edad
Solicita la edad de una persona e imprime si es mayor o menor de edad (mayor de
18 años).
*/
using System;
class MayorDeEdad
{
    static void Main()
    {
        Console.Write("Ingrese su edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        if (edad >= 18)
        {
            Console.WriteLine("Usted es mayor de edad.");
        }
        else
        {
            Console.WriteLine("Usted es menor de edad.");
        }
    }
}
