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

public class Program
{
    public static void Main(string[] args)
    {
        PemrosesData data = new PemrosesData();

        long hasil = data.DapatkanNilaiTerbesar<long>(20, 00, 90);

        Console.WriteLine("Nilai terbesar: " + hasil);
    }
}