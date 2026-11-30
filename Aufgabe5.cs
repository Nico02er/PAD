using System.ComponentModel.Design;

namespace Aufgabe5_interaktive_Kasse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Totalbetrag einlesen
            Console.Write("Totalbetrag des Einkaufs: ");
            int totalbetrag = LeseZahl();
            

            // Bezahlter Betrag einlesen
            Console.Write("Bezahlten Betrag eingeben: ");
            int bezahlterBetrag = LeseZahl();


            // 2. Bezahlvorgang 
            int differenz = BerechneDifferenz(totalbetrag, bezahlterBetrag);
            
            switch (differenz)
            {
                case 0:
                    Console.WriteLine("Vielen Dank für Ihren Einkauf");
                    break;
                case > 0:
                    // Rückgeld
                    SchreibeGruen("Rückgeld " + differenz + " Fr.");
                    break;
                case < 0:
                    // Nachzahlen
                    SchreibeRot("Differenz " + differenz + " Fr.");
                    while(differenz < 0)
                    {
                        if (differenz == 0)
                        {
                            SchreibeGruen("Vielen Dank für Ihren Einkauf");
                        }
                        else if (differenz < 0);
                        {
                            Console.WriteLine("Betrag zum Nachzahlen eingeben: ");
                            int nachbezahlterBetrag = LeseZahl();
                            differenz = nachbezahlterBetrag + differenz;
                            if(differenz < 0)
                            {
                                SchreibeRot("Differenz beträgt noch " + differenz + " Fr.");
                            }
                        }
                          
                    }
                    if (differenz > 0)
                    {
                        SchreibeGruen("Rückgeld: " + differenz + " Fr.");
                    }
                    SchreibeGruen("Vielen Dank für Ihren Einkauf");
                    break;        
            }
        }

        static int LeseZahl()
        {
            int eingabeZahl;
            while(!int.TryParse(Console.ReadLine(), out eingabeZahl))
            {
                Console.WriteLine("Ungültige Eingabe! Bitte eine korrekte Zahl eingeben: ");
            }
            return eingabeZahl;
        }

        static void SchreibeGruen(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static void SchreibeRot(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static int BerechneDifferenz(int totalbetrag, int bezahlterBetrag)
        {
            return bezahlterBetrag - totalbetrag;
            
        }

    }
}
