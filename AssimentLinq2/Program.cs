
using System;
using System.Collections.Generic;
using System.Linq;

class product
{
    public int id { get; set; }
    public string name { get; set; }
    public decimal price { get; set; }
    public int UnitsInStock { get; set; }
    public string category { get; set; }
    public string description { get; set; }
}

class Customer
{
    public string Country { get; set; }
    public decimal OrderValue { get; set; }
    public string CompanyName { get; set; }
}

class Program
{
    static void Main()
    {
        List<product> products = GetProducts();
        List<Customer> customers = GetCustomers();

        // 1
        var q1 = products.OrderByDescending(p => p.price).Take(3);

        // 2
        var q2 = products.Skip(5).Take(5);

        // 3
        var q3 = products.OrderBy(p => p.price).TakeWhile(p => p.price < 25);

        // 4
        bool q4 = products.Where(p => p.category == "Seafood")
                          .All(p => p.UnitsInStock > 0);

        // 5
        int[] ids = { 3, 9, 13, 18 };
        bool q5 = ids.Contains(9);

        // 6
        var q6 = products.GroupBy(p => p.category)
                         .Select(g => new { Category = g.Key, Count = g.Count() });

        // 7
        var q7 = products.GroupBy(p => p.category)
                         .Select(g => new { Category = g.Key, Names = g.Select(p => p.name) });

        // 8
        var q8 = products.GroupBy(p => p.category)
                         .Where(g => g.Count() > 3)
                         .Select(g => g.Key);

        // 9
        var q9 = from c in customers
                 group c by c.Country into g
                 select new
                 {
                     Country = g.Key,
                     Count = g.Count(),
                     TotalOrderValue = g.Sum(x => x.OrderValue)
                 };

        // 10
        int q10 = products.Sum(p => p.UnitsInStock);

        // 11
        decimal cheapest = products.Min(p => p.price);
        decimal mostExpensive = products.Max(p => p.price);

        // 12
        var q12 = products.Select(p => p.category).Distinct();

        // 13
        int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
        int[] setB = { 3, 6, 9, 12, 15, 13 };
        var q13 = setA.Except(setB);

      

        // 14
        string[] list1 = { "Germany", "France", "UK", "Spain" };
        string[] list2 = { "france", "SPAIN", "Italy" };

        var q14 = list1
            .Where(x => !list2.Any(y => y.Equals(x, StringComparison.OrdinalIgnoreCase)));

        // 15
        var dict = products.ToDictionary(p => p.id);
        var product18 = dict.ContainsKey(18) ? dict[18] : null;

        // 16
        var q16 = products.FirstOrDefault(p => p.price > 50);

        // 17
        var q17 = products.FirstOrDefault(p => p.price > 500);

        // 18 (multiplication table for 7)
        var q18 = Enumerable.Range(1, 10)
                            .Select(x => $"7 x {x} = {7 * x}");

        // 19 (even numbers 1-30)
        var q19 = Enumerable.Range(1, 30)
                            .Where(x => x % 2 == 0);

        // 20
        var q20 = products.Take(3).Select(p => p.name)
                          .Concat(customers.Take(3).Select(c => c.CompanyName));

        // 21
        var q21 = products.Zip(customers,
                    (p, c) => $"{p.name} sold to {c.CompanyName}");

        Console.WriteLine("Suiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiii");
    }

    static List<product> GetProducts()
    {
        return new List<product>
        {
            new product { id = 1, name = "Salmon", price = 20, UnitsInStock = 10, category = "Seafood" },
            new product { id = 2, name = "Tuna", price = 15, UnitsInStock = 5, category = "Seafood" },
            new product { id = 3, name = "Bread", price = 5, UnitsInStock = 50, category = "Food" },
            new product { id = 4, name = "Milk", price = 8, UnitsInStock = 30, category = "Dairy" },
            new product { id = 5, name = "Cheese", price = 25, UnitsInStock = 20, category = "Dairy" },
            new product { id = 6, name = "Butter", price = 18, UnitsInStock = 15, category = "Dairy" },
            new product { id = 7, name = "Apple", price = 3, UnitsInStock = 100, category = "Fruit" },
            new product { id = 8, name = "Orange", price = 4, UnitsInStock = 80, category = "Fruit" },
            new product { id = 9, name = "Banana", price = 2, UnitsInStock = 120, category = "Fruit" },
            new product { id = 10, name = "Steak", price = 60, UnitsInStock = 5, category = "Meat" }
        };
    }

    static List<Customer> GetCustomers()
    {
        return new List<Customer>
        {
            new Customer { Country = "USA", OrderValue = 100, CompanyName = "CompanyA" },
            new Customer { Country = "USA", OrderValue = 200, CompanyName = "CompanyB" },
            new Customer { Country = "UK", OrderValue = 150, CompanyName = "CompanyC" },
            new Customer { Country = "UK", OrderValue = 50, CompanyName = "CompanyD" },
            new Customer { Country = "Egypt", OrderValue = 300, CompanyName = "CompanyE" }
        };
    }
}