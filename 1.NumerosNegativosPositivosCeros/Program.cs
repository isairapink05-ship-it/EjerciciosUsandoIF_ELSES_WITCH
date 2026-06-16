

/*20.Clasificación de IMC
Solicita el peso (kg) y la altura (m) de una persona, calcula su Índice de Masa
Corporal (IMC = peso / altura²) y clasifícalo:
< 18.5: Bajo peso, 18.5-24.9: Normal, 25-29.9: Sobrepeso, 30 o más: Obesidad
*/

using System;
class Program
{
    static void Main()
    {
        Console.Write("Ingrese su peso en kg: ");
        double peso = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese su altura en metros: ");
        double altura = Convert.ToDouble(Console.ReadLine());

        double imc = peso / (altura * altura);
        Console.WriteLine($"Su IMC es: {imc:F2}");

        if (imc < 18.5)
        {
            Console.WriteLine("Clasificación: Bajo peso");
        }
        else if (imc >= 18.5 && imc < 25)
        {
            Console.WriteLine("Clasificación: Normal");
        }
        else if (imc >= 25 && imc < 30)
        {
            Console.WriteLine("Clasificación: Sobrepeso");
        }
        else
        {
            Console.WriteLine("Clasificación: Obesidad");
        }
    }
}
