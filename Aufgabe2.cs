using System.ComponentModel.Design;

namespace Aufgabe2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geben Sie eine Zahl ein");
            string eingabeZahl = Console.ReadLine();
            if (int.TryParse(eingabeZahl, out int Zahl)) { Console.WriteLine("Eingabe zu int konvertiert"); } else { Console.WriteLine("Eingabe konnte nicht zu int konvertiert werden"); }
            if (Zahl %2 == 0) { Console.WriteLine("Zahl ist gerade"); } else { Console.WriteLine("Zahl ist ungerade"); }
        }
    }
}
