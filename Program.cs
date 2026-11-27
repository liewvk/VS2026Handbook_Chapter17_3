using System;
using System.Linq;
var items = new (string Name, decimal Price)[]
{
    ("Laptop", 3500.0m),
    ("Mouse", 60.0m),
    ("Monitor", 680.0m)
};
foreach (var item in items) Console.WriteLine($"{item.Name,-20} RM{item.Price,8:F2}");
Console.WriteLine($"Subtotal: RM{items.Sum(x => x.Price):F2}");
Console.WriteLine($"Largest cost: {items.MaxBy(x => x.Price).Name}");

