/* 16. Calculadora de descuentos
Solicita el precio de un producto y aplica descuentos según el monto:
Menos de $50: sin descuento, Entre $50 y $100: 5%, Más de $100: 10%
*/

using System;
class CalculadoraDeDescuentos
{
    static void Main()
    {
        Console.Write("Ingrese el precio del producto: ");
        double precio = Convert.ToDouble(Console.ReadLine());

        double descuento = CalcularDescuento(precio);
        double precioFinal = precio - descuento;

        Console.WriteLine($"Descuento aplicado: ${descuento:F2}");
        Console.WriteLine($"Precio final: ${precioFinal:F2}");
    }

    static double CalcularDescuento(double precio)
    {
        if (precio < 50)
        {
            return 0; 
        }
        else if (precio >= 50 && precio <= 100)
        {
            return precio * 0.05; 
        }
        else
        {
            return precio * 0.10; 
        }
    }
}
