namespace Aufgabe6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int counter = 1;
            Console.Write("Bitte Anzahl der Bauklötze eingeben: ");
            string Eingabe = Console.ReadLine();
            if(int.TryParse(Eingabe, out int AnzBaukloetze)) 
                { 
                    Console.WriteLine("String zu int konvertiert");
                    for(int seite = 1; seite * seite < AnzBaukloetze; seite++ )
                    {
                    Console.WriteLine(AnzBaukloetze + " Bauklötze reichen für ein Quadrat mit Seitenlänge " + seite);
                    }
                } else { Console.WriteLine("String konnte nicht zu int konvertiert werden"); }
            

        }
        
    }
}
