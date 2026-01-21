using System;

class Program
{
    static void Main()
    {
        Feladat1();
        Feladat2();
    }

    static void Feladat1()
    {
        Console.WriteLine("1. feladat:");

        for (int a = 1; a <= 9; a++)
        {
            for (int b = 0; b <= 9; b++)
            {
                int jelenlegi = 10 * a + b;
                int felcserelt = 10 * b + a;

                if (felcserelt == 2 * (jelenlegi + 1))
                {
                    Console.WriteLine("A testvérem életkora: " + jelenlegi);
                }
            }
        }
    }

    static void Feladat2()
    {
        Console.WriteLine("\n2. feladat:");

        for (int a = 1; a <= 9; a++)
        {
            for (int b = 0; b <= 9; b++)
            {
                int eredeti = 10 * a + b;
                int felcserelt = 10 * b + a;
                if (felcserelt == 2 * eredeti - 3)
                {
                    Console.WriteLine("A keresett szám: " + eredeti);
                }
            }
        }
    }
}
