class SimpleDatabase<T>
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
        SimpleDatabase<int> database = new SimpleDatabase<int>();
        database.AddNewData<int>(12);
        database.AddNewData<int>(34);
        database.AddNewData<int>(56);

        database.PrintAllData();
    }
}