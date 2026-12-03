using System;

class Program
{
    static void Main()
    {
        string[] products =
        {
                "Procesor",
                "Video karta",
                "RAM",
                "SSD",
                "Zahranvane"
        };

        double[] prices =
        {
            250,
            600,
            80,
            120,
            100
        };

        Console.WriteLine("KOMPUTEREN MAGAZIN"); 

        for (int i = 0; i < products.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + products[i] + " - " + prices[i] + "evro");
        }

        Console.Write("Izberi product:");
        int choice = int.Parse(Console.ReadLine());

        if (choice >= 1 && choice <= products.Length)
        {
            Console.WriteLine("Избра: " + products[choice - 1]);
            Console.WriteLine("Цена: " + prices[choice - 1] + " evro");
        }
        else
        {
            Console.WriteLine("Nqma takuv produkt");
        }
    }
}