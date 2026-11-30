namespace Aufgabe10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Bitte Anzahl Klötze eingeben: ");
            int kloetze = int.Parse(Console.ReadLine());

            int verwendet = 0;
            int zeile = 1;

            // Solange genug Klötze für die nächste Zeile vorhanden sind
            while (verwendet + (2 * zeile - 1) <= kloetze)
            {
                int inDieserZeile = 2 * zeile - 1;
                verwendet += inDieserZeile;

                Console.WriteLine("Zeile Nr. " + zeile);
                Console.WriteLine("Es bleiben " + (kloetze - verwendet) +
                                  " von " + kloetze + " übrig.");

                // Pyramide bis zur aktuellen Zeile ausgeben
                PyramideAusgeben(zeile);

                zeile++;
            }
        }

        // Unterprogramm zur Ausgabe der Pyramide
        static void PyramideAusgeben(int hoehe)
        {
            for (int i = 1; i <= hoehe; i++)
            {
                int anzahlX = 2 * i - 1;

                // Zentrierung
                Console.Write(new string(' ', hoehe - i));

                // X ausgeben
                Console.WriteLine(new string('X', anzahlX));
            }

            Console.WriteLine();
        }
    }
}
