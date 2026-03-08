using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la ubicación de los caballlos: ");
        string entrada = Console.ReadLine() ?? "";

        string[] caballos = entrada.Split(',');

        // recorrer cada caballo para verificarlo
        for (int i = 0; i < caballos.Length; i++)
        {
            string actual = caballos[i].Trim().ToUpper();

            int x1 = actual[0] - 'A';
            int y1 = actual[1] - '1';

            Console.Write("Analizando caballo en " + actual[1] + actual[0] + " => ");

            List<string> conflictos = new List<string>();

            //Comparar con los caballos anteriores
            for (int j = 0; j < caballos.Length; j++)
            {
                if (i == j)
                    continue;

                string otro = caballos[j].Trim().ToUpper();

                int x2 = otro[0] - 'A';
                int y2 = otro[1] - '1';

                int dx = Math.Abs(x1 - x2);
                int dy = Math.Abs(y1 - y2);

                // verificar el movimimento del caballo
                if ((dx == 2 && dy == 1) || (dx == 1 && dy == 2))
                {
                    conflictos.Add(otro[1] + "" + otro[0]);
                }

            }

            if (conflictos.Count == 0)
            {
                Console.Write("No hay conflicto");
            }
            else
            {
                // ponemos orden a los conflictos
                conflictos.Sort((a, b) => a[1].CompareTo(b[1]));

                foreach (string c in conflictos)
                {
                    Console.Write("Conflicto con " + c + " ");
                }
            }

            Console.WriteLine();
        }
    }
}

