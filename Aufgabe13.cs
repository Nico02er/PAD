using System;

class Program
{
    static void Main()
    {
        // Array für 24 Temperaturwerte
        double[] temperaturen = new double[24];

        Random zufall = new Random();

        // Variablen für höchsten und tiefsten Wert
        double max = double.MinValue;
        double min = double.MaxValue;

        // Array mit Zufallswerten befüllen
        for (int i = 0; i < temperaturen.Length; i++)
        {
            // Zufallszahl zwischen 18.0 und 26.0
            temperaturen[i] = Math.Round(18 + zufall.NextDouble() * 8, 1);

            // Höchsten Wert prüfen
            if (temperaturen[i] > max)
            {
                max = temperaturen[i];
            }

            // Tiefsten Wert prüfen
            if (temperaturen[i] < min)
            {
                min = temperaturen[i];
            }
        }

        // Alle Messungen ausgeben
        Console.WriteLine("Temperaturmessungen:");

        for (int i = 0; i < temperaturen.Length; i++)
        {
            Console.WriteLine($"{i:00}:00 -> {temperaturen[i]} °C");
        }

        // Höchsten und tiefsten Wert ausgeben
        Console.WriteLine();
        Console.WriteLine($"Höchste Temperatur: {max} °C");
        Console.WriteLine($"Tiefste Temperatur: {min} °C");
    }
}