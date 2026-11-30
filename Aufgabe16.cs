using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        int[] data = new int[10];

        // Zufallsdaten erzeugen
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = rnd.Next(1, 100);
        }

        Console.WriteLine("Startarray:");
        Print(data);

        Stopwatch sw = Stopwatch.StartNew();

        QuickSort(data, 0, data.Length - 1);

        sw.Stop();

        Console.WriteLine("\nSortiertes Array:");
        Print(data);

        Console.WriteLine($"\nZeit: {sw.ElapsedTicks} Ticks");
    }

    static void QuickSort(int[] a, int left, int right)
    {
        if (left < right)
        {
            int pivotIndex = Partition(a, left, right);

            Console.WriteLine($"\nPivot bei Index {pivotIndex}");
            Print(a);

            QuickSort(a, left, pivotIndex - 1);
            QuickSort(a, pivotIndex + 1, right);
        }
    }

    static int Partition(int[] a, int left, int right)
    {
        int pivot = a[right];
        int i = left - 1;

        for (int j = left; j < right; j++)
        {
            if (a[j] <= pivot)
            {
                i++;
                Swap(a, i, j);
            }
        }

        Swap(a, i + 1, right);
        return i + 1;
    }

    static void Swap(int[] a, int i, int j)
    {
        int temp = a[i];
        a[i] = a[j];
        a[j] = temp;
    }

    static void Print(int[] a)
    {
        foreach (int x in a)
        {
            Console.Write(x + " ");
        }
        Console.WriteLine();
    }
}