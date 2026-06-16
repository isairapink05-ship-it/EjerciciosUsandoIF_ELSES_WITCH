/* 14. Conversión de calificaciones
Solicita la calificación numérica de un estudiante (0-100) y conviértela en una letra:
90-100: A, 80-89: B, 70-79: C, 60-69: D, 0-59: F */

using System;
class ConversionCalificaciones
{
    static void Main()
    {
        Console.Write("Ingrese la calificación numérica del estudiante (0-100): ");
        int calificacion = int.Parse(Console.ReadLine());

        string letra;

        if (calificacion >= 90 && calificacion <= 100)
        {
            letra = "A";
        }
        else if (calificacion >= 80 && calificacion < 90)
        {
            letra = "B";
        }
        else if (calificacion >= 70 && calificacion < 80)
        {
            letra = "C";
        }
        else if (calificacion >= 60 && calificacion < 70)
        {
            letra = "D";
        }
        else if (calificacion >= 0 && calificacion < 60)
        {
            letra = "F";
        }
        else
        {
            Console.WriteLine("Calificación inválida. Por favor ingrese un número entre 0 y 100.");
            return;
        }

        Console.WriteLine($"La calificación en letra es: {letra}");
    }
}
