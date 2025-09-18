
using System;   

do
{
    Console.Write("Ingrese el valor de m; ");
    int m = int.Parse(Console.ReadLine()!);


    Console.Write("Ingrese el valor de n; ");
    int n = int.Parse(Console.ReadLine()!);

    Console.Write("Ingrese el valor de p; ");
    int p = int.Parse((Console.ReadLine()!));

    int[,] A = new int[m, n];
    int[,] B = new int[n, p];
    int[,] C = new int[m, p];

    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            A[i, j] = (i + 1) * j;
        }
    }


    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < p; j++)
        {
            B[i, j] = (j + 1) * i;
        }
    }

    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < p; j++)

        {
            int suma = 0;
            for (int k = 0; k < n; k++)
            {
                suma += A[i, k] * B[k, j];
            }
            C[i, j] = suma;

        }
    }

    Console.WriteLine("*** Matriz A ***");
    MostrarMatriz(A);

    Console.WriteLine("*** Matriz B ***");
    MostrarMatriz(B);

    Console.WriteLine("*** Matriz C ***");
    MostrarMatriz(C);

    static void MostrarMatriz(int[,] matriz)
    {
        int filas = matriz.GetLength(0);
        int columnas = matriz.GetLength(1);

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write(matriz[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

} while (false);
    




