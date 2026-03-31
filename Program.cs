class PemrosesData
{
    public T DapatkanNilaiTerbesar<T>(T n1, T n2, T n3)
    {
        dynamic terbesar = 0;
        dynamic a = n1;
        dynamic b = n2;
        dynamic c = n3;

        if (a > terbesar)
        {
            terbesar = a;
        }
        if (b > terbesar)
        {
            terbesar = b;
        }
        if (c > terbesar)
        {
            terbesar = c;
        }

        return terbesar;
    }
}

﻿class SimpleDatabase<T>
{
    List<T> storedData = new List<T>();
    List<DateTime> inputDates = new List<DateTime>();

    public SimpleDatabase()
    {
       storedData.Clear();
    }

    public void AddNewData<T>(T data)
    {
        dynamic dataAkhir = data;
        storedData.Add(dataAkhir);
        inputDates.Add(DateTime.Now);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++) {
            Console.WriteLine("Data " + (i + 1) + " berisi: " + storedData[i] + ", yang disimpan pada waktu UTC: " + inputDates[i]);
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {

        PemrosesData data = new PemrosesData();

        long hasil = data.DapatkanNilaiTerbesar<long>(20, 00, 90);

        Console.WriteLine("Nilai terbesar: " + hasil);

        SimpleDatabase<int> database = new SimpleDatabase<int>();
        database.AddNewData<int>(12);
        database.AddNewData<int>(34);
        database.AddNewData<int>(56);

        database.PrintAllData();
    }
}