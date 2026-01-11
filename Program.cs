// See https://aka.ms/new-console-template for more information


//1)

//using System;
//using System.IO;
//using System.Text.Json;
//class Fraction
//{
//    public int Numerator { get; set; }
//    public int Denominator { get; set; }
//    public void Input()
//    {
//        Console.Write("Numerator: ");
//        Numerator = int.Parse(Console.ReadLine());
//        Console.Write("Denominator: ");
//        Denominator = int.Parse(Console.ReadLine());
//    }
//    public void Show()
//    {
//        Console.WriteLine($"{Numerator}/{Denominator}");
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter count: ");
//        int n = int.Parse(Console.ReadLine());
//        Fraction[] arr = new Fraction[n];
//        for (int i = 0; i < n; i++)
//        {
//            arr[i] = new Fraction();
//            arr[i].Input();
//        }
//        string json = JsonSerializer.Serialize(arr);
//        File.WriteAllText("fractions.json", json);
//        string data = File.ReadAllText("fractions.json");
//        Fraction[] loaded = JsonSerializer.Deserialize<Fraction[]>(data);
//        Console.WriteLine("Loaded data:");
//        foreach (var f in loaded)
//            f.Show();
//    }
//}


//2)

//using System;
//using System.IO;
//using System.Text.Json;
//class Magazine
//{
//    public string Name { get; set; }
//    public string Publisher { get; set; }
//    public DateTime ReleaseDate { get; set; }
//    public int Pages { get; set; }
//    public void Input()
//    {
//        Console.Write("Name: ");
//        Name = Console.ReadLine();
//        Console.Write("Publisher: ");
//        Publisher = Console.ReadLine();
//        Console.Write("Release date: ");
//        ReleaseDate = DateTime.Parse(Console.ReadLine());
//        Console.Write("Pages: ");
//        Pages = int.Parse(Console.ReadLine());
//    }
//    public void Show()
//    {
//        Console.WriteLine($"{Name}, {Publisher}, {ReleaseDate.ToShortDateString()}, {Pages}");
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Magazine mag = new Magazine();
//        mag.Input();
//        string json = JsonSerializer.Serialize(mag);
//        File.WriteAllText("magazine.json", json);
//        string data = File.ReadAllText("magazine.json");
//        Magazine loaded = JsonSerializer.Deserialize<Magazine>(data);
//        Console.WriteLine("Loaded magazine:");
//        loaded.Show();
//    }
//}


//3)

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
class Article
{
    public string Title { get; set; }
    public int Symbols { get; set; }
    public string Preview { get; set; }
}
class Magazine
{
    public string Name { get; set; }
    public string Publisher { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int Pages { get; set; }
    public List<Article> Articles { get; set; } = new List<Article>();
    public void Show()
    {
        Console.WriteLine($"{Name}, {Publisher}, {ReleaseDate.ToShortDateString()}, {Pages}");
        foreach (var a in Articles)
            Console.WriteLine($"- {a.Title} ({a.Symbols})");
    }
}
class Program
{
    static void Main()
    {
        Magazine mag = new Magazine
        {
            Name = "Tech Today",
            Publisher = "ITPress",
            ReleaseDate = DateTime.Now,
            Pages = 120
        };
        mag.Articles.Add(new Article
        {
            Title = "C# Serialization",
            Symbols = 3500,
            Preview = "About JSON"
        });
        mag.Articles.Add(new Article
        {
            Title = "Garbage Collector",
            Symbols = 2800,
            Preview = "How GC works"
        });
        string json = JsonSerializer.Serialize(mag);
        File.WriteAllText("magazine_full.json", json);
        string data = File.ReadAllText("magazine_full.json");
        Magazine loaded = JsonSerializer.Deserialize<Magazine>(data);
        Console.WriteLine("Loaded magazine:");
        loaded.Show();
    }
}


