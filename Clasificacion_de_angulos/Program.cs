/* 10. Clasificación de ángulos
Solicita al usuario el valor de un ángulo en grados y determina si es agudo (<90°),
recto (90°), obtuso (>90° y <180°) o llano (180°).
*/
using System;

class ClasificacionDeAngulos
{
    static void Main()
    {
        Console.Write("Ingrese el valor del ángulo en grados: ");
        double angulo = Convert.ToDouble(Console.ReadLine());

        if (angulo < 90)
        {
            Console.WriteLine("El ángulo es agudo.");
        }
        else if (angulo == 90)
        {
            Console.WriteLine("El ángulo es recto.");
        }
        else if (angulo > 90 && angulo < 180)
        {
            Console.WriteLine("El ángulo es obtuso.");
        }
        else if (angulo == 180)
        {
            Console.WriteLine("El ángulo es llano.");
        }
        else
        {
            Console.WriteLine("El valor ingresado no es un ángulo válido.");
        }
    }
}