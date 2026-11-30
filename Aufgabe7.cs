using System.Diagnostics.Metrics;

namespace Aufgabe7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int counter = 1;
            bool weiter = true;
            char eingabe;

            Console.Write("Bitte geben Sie die 1. Note ein ");
            float summe = float.Parse(Console.ReadLine());
            Console.WriteLine("Das ergibt einen Notenschnitt von: " + summe);
            
            do
            {
                
                Console.Write("Noch eine Note eingeben? (J/n) ");
                eingabe = Console.ReadKey().KeyChar;

                if (eingabe == 'n' || eingabe == 'N')
                {
                    weiter = false;
                } else 
                { 
                    weiter = true;
                    counter++;
                    Console.WriteLine();
                    Console.Write("Bitte geben Sie die " + counter + ". Note ein: ");
                    float addsumme = float.Parse(Console.ReadLine());
                    summe = summe + addsumme;

                    float schnitt = BerechneDurchschnitt(summe, counter);
                    Console.WriteLine("Das ergibt einen Notendurchschnitt von: " + schnitt);
                }

            } while (weiter);
            Console.WriteLine();
            Console.WriteLine("Vielen Dank!");
        }

        static float BerechneDurchschnitt(float summe, int counter)
        {
            return summe / counter;
        }
    }
}
