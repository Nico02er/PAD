using System;

class Program
{
    static void Main()
    {
        bool wasserVorhanden = true;
        bool kaffeepulverVorhanden = true;

        Console.WriteLine("Kaffee kochen");

        if (!wasserVorhanden)
        {
            Console.WriteLine("Kein Wasser vorhanden. Kaffee kann nicht gekocht werden.");
            return;
        }

        if (!kaffeepulverVorhanden)
        {
            Console.WriteLine("Kein Kaffeepulver vorhanden. Kaffee kann nicht gekocht werden.");
            return;
        }

        Console.WriteLine("Wasser wird erhitzt.");
        Console.WriteLine("Kaffee wird in die Tasse gegeben.");

        Console.Write("Möchtest du Zucker? (ja/nein): ");
        string zuckerAntwort = Console.ReadLine();

        if (zuckerAntwort == "ja")
        {
            Console.WriteLine("Zucker wird hinzugefügt.");
        }
        else
        {
            Console.WriteLine("Kein Zucker wird hinzugefügt.");
        }

        Console.Write("Möchtest du Milch? (ja/nein): ");
        string milchAntwort = Console.ReadLine();

        if (milchAntwort == "ja")
        {
            Console.WriteLine("Milch wird hinzugefügt.");
        }
        else
        {
            Console.WriteLine("Keine Milch wird hinzugefügt.");
        }

        int ruehren = 0;

        while (ruehren < 3)
        {
            Console.WriteLine("Kaffee wird umgerührt.");
            ruehren++;
        }

        Console.WriteLine("Der Kaffee ist fertig. Guten Appetit!");
    }
}