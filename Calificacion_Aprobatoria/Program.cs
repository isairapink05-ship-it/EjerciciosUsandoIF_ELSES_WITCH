/* 6. Calificación aprobatoria
Solicita la calificación de un estudiante (0-100) y determina si aprobó (mínimo 60) o
reprobó.
*/

using System;
class CalificacionAprobatoria
{
    static void Main()
    {
        Console.Write("Ingrese la calificación del estudiante (0-100): ");
        int calificacion = Convert.ToInt32(Console.ReadLine());

        if (calificacion >= 60)
        {
            Console.WriteLine("El estudiante aprobó.");
        }
        else
        {
            Console.WriteLine("El estudiante reprobó.");
        }
    }
}
