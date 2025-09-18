using System;



do
{
    Console.Write("Ingrese el tamaño del Rombo o Presione Ctrl + c para salir: ");
    var numString = Console.ReadLine();
    var numInt = int.Parse(numString!);

    if (numInt % 2 == 0)
    {
        Console.Write($"El numero debe de ser Impar.");
    }

    int mitad = numInt / 2;

    for (int i = 0; i < numInt; i++)
    {
        int espacios = Math.Abs(mitad - i);
        int ancho = numInt - 2 * espacios;

        for (int j = 0; j < espacios; j++)
        
            Console.Write(" ");
        


        for (int j = 0; j < ancho; j++)
        {
            if (j == 0 || j == ancho - 1)
            {
                Console.Write("#");

            }
            else
            {
                Console.Write(" ");
            }

        }
        Console.WriteLine();


    }

} while (false);
