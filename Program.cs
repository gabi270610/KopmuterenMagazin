using System;
using System.Text;

class Program
{
    private static readonly Dictionary<string, int> stock = new()
    {
        ["Procesor"] = 5,
        ["Video karta"] = 3,
        ["RAM"] = 10,
        ["SSD"] = 8,
        ["Zahranvane"] = 6
    };

    private static readonly Dictionary<string, decimal> prices = new()
    {
        ["Procesor"] = 250m,
        ["Video karta"] = 600m,
        ["RAM"] = 80m,
        ["SSD"] = 120m,
        ["Zahranvane"] = 100m
    };

    private static readonly Dictionary<string, int> cart = new();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\nКОМПЮТЪРЕН МАГАЗИН");
            Console.WriteLine("1. Покажи продукти");
            Console.WriteLine("2. Добави в кошницата");
            Console.WriteLine("3. Премахни от кошницата");
            Console.WriteLine("4. Покажи кошницата");
            Console.WriteLine("5. Направи поръчка");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Невалиден избор.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ShowProducts();
                    break;
                case 2:
                    AddToCart();
                    break;
                case 3:
                    RemoveFromCart();
                    break;
                case 4:
                    ShowCart();
                    break;
                case 5:
                    PlaceOrder();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Невалиден избор.");
                    break;
            }
        }
    }

    static void ShowProducts()
    {
        Console.WriteLine("\nНалични продукти:");
        int number = 1;

        foreach (var product in stock)
        {
            Console.WriteLine($"{number}. {product.Key} - {prices[product.Key]:0.00} EUR - наличност: {product.Value}");
            number++;
        }
    }

    static string? SelectProduct()
    {
        string[] productNames = stock.Keys.ToArray();
        ShowProducts();
        Console.Write("Номер на продукт: ");

        if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > productNames.Length)
        {
            Console.WriteLine("Невалиден номер на продукт.");
            return null;
        }

        return productNames[number - 1];
    }

    static void AddToCart()
    {
        string? product = SelectProduct();
        if (product == null)
        {
            return;
        }

        int currentQuantity = cart.GetValueOrDefault(product);
        Console.Write("Количество: ");

        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
        {
            Console.WriteLine("Количеството трябва да е положително цяло число.");
            return;
        }

        if (currentQuantity + quantity > stock[product])
        {
            Console.WriteLine($"Налични са само {stock[product]} броя от {product}. В кошницата вече има {currentQuantity}.");
            return;
        }

        cart[product] = currentQuantity + quantity;
        Console.WriteLine($"Добавено: {quantity} x {product}");
    }

    static void RemoveFromCart()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошницата е празна.");
            return;
        }

        Console.WriteLine("Продукти в кошницата:");
        string[] cartProducts = cart.Keys.ToArray();

        for (int i = 0; i < cartProducts.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {cartProducts[i]} - {cart[cartProducts[i]]} бр.");
        }

        Console.Write("Номер за премахване: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > cartProducts.Length)
        {
            Console.WriteLine("Невалиден номер на продукт.");
            return;
        }

        string product = cartProducts[number - 1];
        cart.Remove(product);
        Console.WriteLine($"Премахнат: {product}");
    }

    static void ShowCart()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошницата е празна.");
            return;
        }

        decimal subtotal = 0m;
        Console.WriteLine("\nКошница:");

        foreach (var item in cart)
        {
            decimal lineTotal = prices[item.Key] * item.Value;
            subtotal += lineTotal;
            Console.WriteLine($"{item.Key} x {item.Value} - {prices[item.Key]:0.00} EUR/бр. = {lineTotal:0.00} EUR");
        }

        decimal discount = subtotal > 1000m ? subtotal * 0.05m : 0m;
        decimal total = subtotal - discount;

        Console.WriteLine($"Междинна сума: {subtotal:0.00} EUR");
        if (discount > 0m)
        {
            Console.WriteLine($"Отстъпка 5%: -{discount:0.00} EUR");
        }
        Console.WriteLine($"Обща цена: {total:0.00} EUR");
    }

    static void PlaceOrder()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошницата е празна. Няма какво да се поръча.");
            return;
        }

        decimal subtotal = 0m;
        foreach (var item in cart)
        {
            stock[item.Key] -= item.Value;
            subtotal += prices[item.Key] * item.Value;
        }

        decimal discount = subtotal > 1000m ? subtotal * 0.05m : 0m;
        decimal total = subtotal - discount;

        Console.WriteLine($"Поръчката е направена. Общата сума е {total:0.00} EUR.");
        cart.Clear();
    }
}