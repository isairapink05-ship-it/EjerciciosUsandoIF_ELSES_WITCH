/* 18. Evaluación de temperatura
Solicita la temperatura en grados Celsius e imprime un mensaje dependiendo del
valor:
○ Menos de 0°C: “Hace mucho frío”
○ Entre 0°C y 20°C: “Clima fresco”
○ Entre 21°C y 30°C: “Clima agradable”
○ Más de 30°C: “Hace mucho calor”
*/

using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la temperatura en grados Celsius: ");
        double temperatura = Convert.ToDouble(Console.ReadLine());

        if (temperatura < 0)
        {
            Console.WriteLine("Hace mucho frío");
        }
        else if (temperatura >= 0 && temperatura <= 20)
        {
            Console.WriteLine("Clima fresco");
        }
        else if (temperatura > 20 && temperatura <= 30)
        {
            Console.WriteLine("Clima agradable");
        }
        else
        {
            Console.WriteLine("Hace mucho calor");
        }
    }
}