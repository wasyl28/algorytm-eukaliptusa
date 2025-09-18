using System;

class Program

{



    static int Nwd(int a, int b)

    {

        if (a < 0 || b < 0)

            throw new ArgumentException("Argumenty musza byc nieujemne.");



        if (a == 0) return b;

        if (b == 0) return a;

        while (a != b)

        {

            if (a > b)

                a = a - b;

            else

                b = b - a;

        }

        return a; 

    }

    static void Main()

    {

        Console.WriteLine("Program oblicza NWD dwoch liczb calkowitych (algorytm Euklidesa - odejmowania).");

        int a = ReadPositiveInt("Podaj a: ");

        int b = ReadPositiveInt("Podaj b: ");

        try

        {

            int result = Nwd(a, b);

            Console.WriteLine($"NWD({a}, {b}) = {result}");

        }

        catch (ArgumentException ex)

        {

            Console.WriteLine("Blad: " + ex.Message);

        }

        Console.WriteLine("Koniec. Nacisnij dowolny klawisz...");

        Console.ReadKey();

    }



    static int ReadPositiveInt(string prompt)

    {

        while (true)

        {

            Console.Write(prompt);

            string line = Console.ReadLine();

            if (int.TryParse(line, out int value))

            {

                if (value >= 0)

                    return value;

                else

                    Console.WriteLine("Podaj liczbe nieujemna.");

            }

            else

            {

                Console.WriteLine("Nieprawidlowy format. Podaj liczbe calkowita.");

            }

        }

    }

}
