using System.ComponentModel.DataAnnotations;

namespace Aufgabe4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Einlesen
            Console.Write("Geben Sie ein beliebiges Wort ein : ");
            string Eingabe = Console.ReadLine();

            // Prüfen
            int Laenge = Eingabe.Length;
            char ErstesZeichen = Eingabe[0];
            char LetztesZeichen = Eingabe[^1];
            bool StartGrossBuchstaben = Char.IsUpper(ErstesZeichen);
            bool EnthaeltBuchstabeA = Eingabe.Contains("a");

            // Ausgeben
            Console.WriteLine("Die Laenge des Wortes ist: " + Laenge);
            Console.WriteLine("Das erste Zeichen des Wortes ist: " + ErstesZeichen);
            Console.WriteLine("Das letzte Zeichen des Wortes ist: " + LetztesZeichen);
            if (StartGrossBuchstaben) { Console.WriteLine("Das Wort startet mit einem Grossbuchstaben"); } else { Console.WriteLine("Das Wort startet nicht mit einem Grossbuchstaben"); }
            if (EnthaeltBuchstabeA) { Console.WriteLine("Das Wort enthaelt den Buchstaben 'a'"); } else { Console.WriteLine("Das Wort enthaelt nicht den Buchstaben 'a'"); }
        }
    }
}
