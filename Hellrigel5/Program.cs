using System;
using System.Collections.Generic;

class Product
{
    // Свойства класса
    public int ProductID { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    // Конструктор для инициализации всех свойств
    public Product(int productId, string name, decimal price, int quantity)
    {
        ProductID = productId;
        Name = name;
        Price = price;
        Quantity = quantity;
    }

   
    public void PrintInfo()
    {
        Console.WriteLine($"ID: {ProductID}, Название: {Name}, Цена: {Price:C}, Количество: {Quantity}");
    }
}

class Program
{
    static List<Product> products = new List<Product>();

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n+++ Управление товарами +++");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Удалить товар");
            Console.WriteLine("3. Показать все товары");
            Console.WriteLine("4. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    RemoveProduct();
                    break;
                case "3":
                    ShowAllProducts();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

   
    static void AddProduct()
    {
        try
        {
            Console.Write("Введите ID товара: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();

            Console.Write("Введите цену товара: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Введите количество: ");
            int quantity = int.Parse(Console.ReadLine());

            Product newProduct = new Product(id, name, price, quantity);
            products.Add(newProduct);
            Console.WriteLine("Товар успешно добавлен!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка ввода! Проверьте правильность данных.");
        }
    }

    
    static void RemoveProduct()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Список товаров пуст!");
            return;
        }

        Console.Write("Введите ID товара для удаления: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            Product productToRemove = products.Find(p => p.ProductID == id);
            if (productToRemove != null)
            {
                products.Remove(productToRemove);
                Console.WriteLine("Товар успешно удален!");
            }
            else
            {
                Console.WriteLine("Товар с таким ID не найден!");
            }
        }
        else
        {
            Console.WriteLine("Неверный формат ID!");
        }
    }

    //отображения
    static void ShowAllProducts()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Список товаров пуст!");
            return;
        }

        Console.WriteLine("\n=== Список всех товаров ===");
        foreach (var product in products)
        {
            product.PrintInfo();
        }

        // Доп инф
        Console.WriteLine($"\nОбщее количество товаров: {products.Count}");
        decimal totalValue = 0;
        foreach (var product in products)
        {
            totalValue += product.Price * product.Quantity;
        }
        Console.WriteLine($"Общая стоимость всех товаров: {totalValue:C}");
    }
}