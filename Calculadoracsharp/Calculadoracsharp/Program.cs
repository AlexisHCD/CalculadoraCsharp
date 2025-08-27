using System;

class Program
{
    // Funciones para cada operación
    static double Suma(double a, double b)
    {
        return a + b;
    }

    static double Resta(double a, double b)
    {
        return a - b;
    }

    static double Multiplicacion(double a, double b)
    {
        return a * b;
    }

    static string Division(double a, double b)
    {
        if (b == 0)
        {
            return "No se puede dividir por cero";
        }
        return (a / b).ToString();
    }

    static void Calculadora()
    {
        Console.WriteLine("Selecciona operación:");
        Console.WriteLine("1. Suma");
        Console.WriteLine("2. Resta");
        Console.WriteLine("3. Multiplicación");
        Console.WriteLine("4. División");
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Calculadora();
            Console.Write("Ingresa el número de la operación (1/2/3/4): ");
            string opcion = Console.ReadLine();

            if (opcion == "1" || opcion == "2" || opcion == "3" || opcion == "4")
            {
                try
                {
                    Console.Write("Ingresa el primer número: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Ingresa el segundo número: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    switch (opcion)
                    {
                        case "1":
                            Console.WriteLine($"{num1} + {num2} = {Suma(num1, num2)}");
                            break;
                        case "2":
                            Console.WriteLine($"{num1} - {num2} = {Resta(num1, num2)}");
                            break;
                        case "3":
                            Console.WriteLine($"{num1} * {num2} = {Multiplicacion(num1, num2)}");
                            break;
                        case "4":
                            Console.WriteLine($"{num1} / {num2} = {Division(num1, num2)}");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Por favor ingresa números válidos.");
                }
            }
            else
            {
                Console.WriteLine("Opción no válida, ingresa un número entre 1 y 4.");
            }

            Console.Write("¿Deseas realizar otra operación (S/N)? ");
            string siguiente = Console.ReadLine();
            if (siguiente.ToLower() != "s")
            {
                Console.WriteLine("¡Gracias por usar la calculadora!");
                break;
            }
        }
    }
}
