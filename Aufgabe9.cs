namespace Aufgabe9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bitte Anzahl Klötze eingeben: ");
            int AnzKloetze = int.Parse(Console.ReadLine());
            int uebrigeKloetze = AnzKloetze;
            int aktuelleZeile = 1;

            while (uebrigeKloetze >= (aktuelleZeile * 2) - 1)
            {
                int benoetigteKloetze = (aktuelleZeile * 2) - 1;
                uebrigeKloetze = uebrigeKloetze - benoetigteKloetze;
                Console.WriteLine("Zeile Nr. " + aktuelleZeile);
                Console.WriteLine("Es bleiben " + uebrigeKloetze + " von " + AnzKloetze);
                aktuelleZeile++;
            }

        }
    }
}
