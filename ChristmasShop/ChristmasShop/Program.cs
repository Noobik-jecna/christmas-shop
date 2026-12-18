namespace ChristmasShop;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Merry Christmas!");
        List<Present> presents = new List<Present>();
        LoadPresents(presents);
    }

    static void LoadPresents(List<Present> presents)
    {
        int end = 0;
        do
        {
            Console.Write("\nWhat should Santa give? (end program=0): ");
            string present = Console.ReadLine();
            if (present == "0")
                end = 1;
            else
            {
                Console.Write("And what about the price?: ");
                double price = double.Parse(Console.ReadLine());
                presents.Add(new Present(price,present));
            }
        } while (end == 0);
        Console.WriteLine(ListOfPresents(presents));
        ChristmasTree();
        AmountOfPresents(presents);
    }

    private static string ListOfPresents(List<Present> presents)
    {
        string result = "Presents:\n";
        int i = 0;
        double finalPrice = 0;
        foreach (Present present in presents)
        { 
            result += $"{i+1}.- {presents[i]}\n";
            finalPrice += present.Price;
            i++;
        }
        result += $"\nPrice for all presents: {finalPrice}";
        return result;
    }

    private static void AmountOfPresents(List<Present> presents)
    {
        Console.WriteLine($"Amount of presents: {presents.Count}");
        Console.ReadKey();
    }

    private static void ChristmasTree()
    {
        Console.Write("What should be the height of our Christmas tree?: ");
        uint height = UInt32.Parse(Console.ReadLine());
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < height-i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 0; j < 2*i-1; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        for (int i = 0; i < height/3; i++)
        {
            for (int j = 0; j <height-1; j++)
            {
                Console.Write(" ");
            }
            Console.WriteLine("|");
        }
    }
}