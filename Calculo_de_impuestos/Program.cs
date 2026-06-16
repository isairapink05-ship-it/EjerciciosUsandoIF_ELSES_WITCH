/* 11. Cálculo de impuestos
Pide al usuario su salario mensual y aplica los siguientes impuestos:
○ Menos de 10,000: 0%
○ Entre 10,000 y 30,000: 10%
○ Más de 30,000: 20% */

using System;
class CalculoDeImpuestos
{
    static void Main()
    {
        Console.Write("Ingrese su salario mensual: ");
        double salario = Convert.ToDouble(Console.ReadLine());
        double impuesto;

        if (salario < 10000)
        {
            impuesto = 0;
        }
        else if (salario >= 10000 && salario <= 30000)
        {
            impuesto = salario * 0.10;
        }
        else
        {
            impuesto = salario * 0.20;
        }

        Console.WriteLine($"El impuesto a pagar es: {impuesto}");
    }
}