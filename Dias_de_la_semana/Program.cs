/* 7. Día de la semana
Escribe un programa que solicite un número del 1 al 7 y muestre el día de la
semana correspondiente (1 es lunes, 7 es domingo).
*/
using System;
class DiaDeLaSemana
{
    static void Main()
    {
        Console.Write("Ingrese un número del 1 al 7: ");
        int numero = int.Parse(Console.ReadLine());

        string diaSemana;

        switch (numero)
        {
            case 1:
                diaSemana = "Lunes";
                break;
            case 2:
                diaSemana = "Martes";
                break;
            case 3:
                diaSemana = "Miércoles";
                break;
            case 4:
                diaSemana = "Jueves";
                break;
            case 5:
                diaSemana = "Viernes";
                break;
            case 6:
                diaSemana = "Sábado";
                break;
            case 7:
                diaSemana = "Domingo";
                break;
            default:
                diaSemana = "Número inválido. Por favor, ingrese un número del 1 al 7.";
                break;
        }

        Console.WriteLine(diaSemana);
    }
}
