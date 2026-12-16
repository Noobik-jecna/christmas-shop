namespace ChristmasShop;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Merry Christmas!");
        List<string> presents = new List<string>();
        LoadPresents(presents);
    }

    static void LoadPresents(List<string> presents)
    {
        int end = 0;
        do
        {
            Console.Write("What should Santa give? (end program=0): ");
            string present = Console.ReadLine();
            if (present == "0")
                end = 1;
            else
                presents.Add(present);
        } while (end == 0);
        Console.WriteLine(ListOfPresents(presents));
        AmountOfPresents(presents);
    }

    private static string ListOfPresents(List<string> presents)
    {
        string result = "Presents:\n";
        for (int i = 0; i < presents.Count; i++)
        { 
            result += $"{i+1}.- {presents[i]}\n";
        }
        return result;
    }

    private static void AmountOfPresents(List<string> presents)
    {
        Console.WriteLine($"Amount of presents: {presents.Count}");
        Console.ReadKey();
    }
}