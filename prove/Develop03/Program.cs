using System;

class Program
{
    static void Main(string[] args)
    {
        List<Scripture> scriptures = new List<Scripture>();

        scriptures.Add(
            new Scripture(
                new Reference("Amos", 3, 7), "Surely the Lord God will do nothing, but he revealeth his secret unto his servants the prophets."
            )
        );

        scriptures.Add(
            new Scripture(
                new Reference("Matthew", 5, 14, 16), "Ye are the light of the world. A city that is set on an hill cannot be hid. Neither do men light a candle, and put it under a bushel, but on a candlestick; and it giveth light unto all that are in the house. Let your light so shine before men, that they may see your good works, and glorify your Father which is in heaven."
            )
        );

        Random random = new Random();
        int index = random.Next(scriptures.Count);

        Scripture scripture = scriptures[index];

        while (!scripture.IsCompletelyHidden())
        {
            Console.Clear();
            scripture.Display();

            Console.WriteLine();
            Console.WriteLine("Press enter to hide words or type quit.");

            string input = Console.ReadLine();

            if (input?.ToLower() == "quit")
            {
                break;
            }
            scripture.HideRandomWords(2);
        }

        Console.Clear();
        scripture.Display();
        Console.WriteLine("\nWhole scripture is hidden!");
    }
}