/* 19. Conversión de horas a turnos
Pide la hora (0-23) y determina si es "Mañana" (6-11), "Tarde" (12-17), "Noche"
(18-23) o "Madrugada" (0-5).
*/

using System;
class ConversionHorasTurnos
{
    static void Main()
    {
        Console.Write("Ingrese la hora: ");
        int hora = Convert.ToInt32(Console.ReadLine());

        if (hora >= 6 && hora <= 11)
        {
            Console.WriteLine("Mañana");
        }
        else if (hora >= 12 && hora <= 17)
        {
            Console.WriteLine("Tarde");
        }
        else if (hora >= 18 && hora <= 23)
        {
            Console.WriteLine("Noche");
        }
        else if (hora >= 0 && hora <= 5)
        {
            Console.WriteLine("Madrugada");
        }
        else
        {
            Console.WriteLine("Hora inválida. Por favor ingrese un valor entre 0 y 23.");
        }
    }
}