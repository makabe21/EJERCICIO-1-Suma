using System;

class Program
{
    static void Main()
    {
        // Declaración de variables
        double num1, num2, suma;

        Console.WriteLine("===== SUMA DE DOS NÚMEROS =====");

        // Entrada de datos
        Console.Write("Ingrese el primer número: ");
        num1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        num2 = double.Parse(Console.ReadLine());

        // Operación
        suma = num1 + num2;

        // Salida de resultado
        Console.WriteLine($"La suma de {num1} + {num2} es = {suma}");

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}

