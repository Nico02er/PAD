using System.Runtime.Serialization;

namespace Aufgabe3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Zahlen einlesen
            Console.Write("Geben Sie die erste Zahl ein : ");
            int zahlEins = int.Parse(Console.ReadLine());
            Console.Write("Geben Sie die zweite Zahl ein : ");
            int zahlZwei = int.Parse(Console.ReadLine());

            // Berechnungen
            int summe = zahlEins + zahlZwei;
            int groesserWert = Math.Max(zahlEins, zahlZwei);
            int kleinererWert = Math.Min(zahlEins, zahlZwei);
            int differenz = groesserWert - kleinererWert;

            // Darstellen
            Console.WriteLine("Die Summe ist : " + summe);
            Console.WriteLine("Der grössere Wert ist : " + groesserWert);
            Console.WriteLine("Die Differenz ist : " + differenz);
        }
    }
}
