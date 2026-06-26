// TP 6 - Ejercicio 1

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- TP 6 - Ejercicio 1");
        Console.WriteLine("Ingrese un número entero positivo.");

        string input = Console.ReadLine();

        //Validacion del numero (entero & >0)
    
        if(EsNumeroValido(input, out int numero))
        {
            int invertido = InvertirNum(numero);
            Console.WriteLine($"El numero invertido es: {invertido}");
        }
        else
        {
            Console.WriteLine("Error: debe ingresar un número entero positivo");
        }

    }

    
    static bool EsNumeroValido(string texto, out int numero)
    {
        bool esEntero = int.TryParse(texto, out numero);
        return esEntero && numero > 0;
    }
    
    static int InvertirNum(int numero)
    {
        int invertido = 0;
        int aux = numero;

        while(aux > 0)
        {
            int digito = aux % 10;
            invertido = invertido * 10 + digito;
            aux = aux / 10;
        }

        return invertido;
    }

}

