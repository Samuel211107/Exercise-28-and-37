using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la viga: ");
        string viga = Console.ReadLine() ?? "";

        if (viga.Length == 0)
        {
            Console.WriteLine("La viga está mal construida!");
            return;
        }

        //variables para realizar el cálculo
        int resistencia = 0;
        int pesoTotal = 0;
        int contador = 0;
        int pesoSecuencia = 0;

        // Determinar resistencia de la base
        if (viga[0] == '%')
            resistencia = 10;
        else if (viga[0] == '&')
            resistencia = 30;
        else if (viga[0] == '#')
            resistencia = 90;
        else
        {
            Console.WriteLine("La viga está mal construida!");
            return;
        }

        // Uso del bucle for para recorrer la viga y calcular el peso total
        for (int i = 1; i < viga.Length; i++)
        {
            char c = viga[i];

            if (c == '=')
            {
                contador++;
                pesoSecuencia += contador;
            }
            else if (c == '*')
            {
                if (i == 1 || viga[i - 1] != '=')
                {
                    Console.WriteLine("La viga está mal construida!");
                    return;
                }

                pesoTotal += pesoSecuencia * 2;

                contador = 0;
                pesoSecuencia = 0;
            }
            else
            {
                Console.WriteLine("La viga está mal construida!");
                return;
            }
        }
        // sumar peso de la última secuencia
        pesoTotal += pesoSecuencia;

        // comparar peso total con resistencia
        if (pesoTotal <= resistencia)
            Console.WriteLine("La viga soporta el peso!");
        else
            Console.WriteLine("La viga NO soporta el peso!");
    }
}
