namespace DockerAppLeninSort;

class Program
{
    private static readonly string[] Mushrooms = GetMushrooms();
    
    static void Main(string[] args)
    {
        Console.WriteLine("==== LeninSort ====");
        while (true)
        {
            Console.Write("Введите массив целых чисел: ");
            string[] inputStrings = (Console.ReadLine() ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            int[] inputNumbers = new int[inputStrings.Length];
            bool retry = false;
            for (int i = 0; i < inputStrings.Length; i++)
            {
                if (!int.TryParse(inputStrings[i], out inputNumbers[i]))
                {
                    Console.WriteLine("В массиве есть нецелые числа!");
                    retry = true;
                    break;
                }
            }
            if (retry) continue;
            Console.Write("Отсортированный массив: ");
            Console.WriteLine(string.Join(", ", LeninSort(inputNumbers)));
        }
    }

    private static string[] LeninSort(int[] array)
    {
        if (array.Length == 0) return [];

        string[] result = array.Select(x => x.ToString()).ToArray();
        
        int prevItem = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            int curItem = array[i];
            
            if (curItem < prevItem)
                result[i] = Mushrooms[Random.Shared.Next(0, Mushrooms.Length)];
            else
                prevItem = curItem;
        }
        return result;
    }

    private static string[] GetMushrooms()
    {
        return File.ReadAllLines("mushrooms.txt").Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
    }
}