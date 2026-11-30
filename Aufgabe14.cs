using System;
using System.Threading;

class Program
{
    static int breite = 20;
    static int hoehe = 20;

    static char[,] feld = new char[20, 20];

    static int spielerX = 0;
    static int spielerY = 0;

    static int punkte = 0;

    static Random rnd = new Random();

    static void Main()
    {
        Console.CursorVisible = false;

        SpielfeldErstellen();

        bool spielLaeuft = true;

        while (spielLaeuft)
        {
            ZeichneSpielfeld();

            ConsoleKeyInfo taste = Console.ReadKey(true);

            int neuesX = spielerX;
            int neuesY = spielerY;

            switch (taste.Key)
            {
                case ConsoleKey.UpArrow:
                    neuesY--;
                    break;

                case ConsoleKey.DownArrow:
                    neuesY++;
                    break;

                case ConsoleKey.LeftArrow:
                    neuesX--;
                    break;

                case ConsoleKey.RightArrow:
                    neuesX++;
                    break;

                case ConsoleKey.Escape:
                    spielLaeuft = false;
                    continue;
            }

            // Randprüfung
            if (neuesX < 0 || neuesX >= breite ||
                neuesY < 0 || neuesY >= hoehe)
            {
                GameOver();
                break;
            }

            // Hindernis getroffen
            if (feld[neuesY, neuesX] == 'X')
            {
                GameOver();
                break;
            }

            // Alte Position markieren
            feld[spielerY, spielerX] = 'O';

            // Neue Position
            spielerX = neuesX;
            spielerY = neuesY;

            punkte++;
        }
    }

    static void SpielfeldErstellen()
    {
        // Leeres Feld
        for (int y = 0; y < hoehe; y++)
        {
            for (int x = 0; x < breite; x++)
            {
                feld[y, x] = ' ';
            }
        }

        // Zufällige Hindernisse
        for (int i = 0; i < 80; i++)
        {
            int x = rnd.Next(breite);
            int y = rnd.Next(hoehe);

            // Startfeld frei lassen
            if (x != spielerX || y != spielerY)
            {
                feld[y, x] = 'X';
            }
        }
    }

    static void ZeichneSpielfeld()
    {
        Console.Clear();

        for (int y = 0; y < hoehe; y++)
        {
            for (int x = 0; x < breite; x++)
            {
                // Spieler anzeigen
                if (x == spielerX && y == spielerY)
                {
                    Console.Write("O");
                }
                else
                {
                    Console.Write(feld[y, x]);
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("Punkte: " + punkte);
    }

    static void GameOver()
    {
        Console.Clear();
        Console.WriteLine("GAME OVER!");
        Console.WriteLine("Punkte: " + punkte);

        Thread.Sleep(3000);
    }
}