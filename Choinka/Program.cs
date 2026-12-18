using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Podaj liczbę poziomów choinki (3 - 15): ");
        int poziomy = int.Parse(Console.ReadLine());

        if (poziomy < 3)
        {
            Console.WriteLine("Choinka musi mieć przynajmniej 3 poziomy.");
            return;
        }
        if (poziomy > 15)
        {
            Console.WriteLine("Choinka nie może mieć więcej niż 15 poziomów.");
            return;
        }

        Console.WriteLine("Podaj liczbę prezentów: ");
        int prezenty = int.TryParse(Console.ReadLine(), out int Prezenty) ? Prezenty : 0;

        int pien = 2;
        if (poziomy >= 6 && poziomy <= 9)
        {
            pien = 3;
        }
        else if (poziomy >= 10 && poziomy <= 15)
        {
            pien = 4;
        }

        char[] ozdoby = { '*', '-', '@', '#', ' ' };
        Random losuj = new Random();

        int spacje = poziomy * 2;

        for (int i = 0; i < spacje; i++) Console.Write(" ");
        Console.WriteLine("*");

        for (int p = 1; p <= poziomy; p++)
        {
            int iloscSpacji1 = spacje - (p * 2 - 1);
            for (int s = 0; s < iloscSpacji1; s++) Console.Write(" ");

            Console.Write("/");
            int szerokosc1 = (p - 1) * 4 + 1;
            for (int w = 0; w < szerokosc1; w++)
            {
                if (p == 1)
                {
                    Console.Write(" ");
                }
                else
                {
                    if (w % 2 == 1)
                        Console.Write(ozdoby[losuj.Next(ozdoby.Length)]);
                    else
                        Console.Write(" ");
                }
            }
            Console.WriteLine("\\");

            int iloscSpacji2 = spacje - (p * 2);
            for (int s = 0; s < iloscSpacji2; s++) Console.Write(" ");

            Console.Write("/");
            int szerokosc2 = (p - 1) * 4 + 3;
            for (int w = 0; w < szerokosc2; w++)
            {
                Console.Write("_");
            }
            Console.WriteLine("\\");
        }

        int spacjePien = spacje - 1;

        for (int i = 1; i <= pien; i++)
        {
            if (i == pien)
            {
                int prezenty1 = prezenty / 2;
                int prezenty2 = prezenty - prezenty1;

                int spacjePrzedPrezentami = spacjePien - (prezenty1 * 4);
                for (int s = 0; s < spacjePrzedPrezentami; s++) Console.Write(" ");

                for (int p = 0; p < prezenty1; p++)
                {
                    char prezent = (p % 2 == 0) ? '#' : '@';
                    Console.Write("[" + prezent + "] ");
                }

                Console.Write("|_|");

                for (int pr = 0; pr < prezenty2; pr++)
                {
                    char prezent = (pr % 2 == 0) ? '@' : '#';
                    Console.Write(" [" + prezent + "]");
                }
                Console.WriteLine();
            }
            else
            {
                for (int s = 0; s < spacjePien; s++) Console.Write(" ");
                Console.WriteLine("| |");
            }
        }
    }
}