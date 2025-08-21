using static Assingment_LINQ.ListGenerator;
using System.IO;
using System.Linq;
namespace Assingment_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ – Element Operators
            #region Problem 1
            //var firstOutOfStock = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine("First out of stock: " + firstOutOfStock);
            #endregion
            #region Problem 2
            //var expensiveProduct = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine("Expensive product: " + (expensiveProduct?.ProductName ?? "None")); 
            #endregion
            #region Problem 3
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var secondGreaterThanFive = arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine("Second > 5: " + secondGreaterThanFive); 
            #endregion

            #endregion
            #region LINQ – Aggregate Operators
            #region Problem 1
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var oddCount = arr.Count(n => n % 2 != 0);
            //Console.WriteLine("Odd numbers count: " + oddCount); 
            #endregion
            #region Problem 2
            //var customerOrders = from c in CustomerList
            //                     select new { c.CustomerID, OrderCount = c.Orders.Length };
            //foreach (var c in customerOrders)
            //    Console.WriteLine($"{c.CustomerID} -> {c.OrderCount}"); 
            #endregion
            #region Problem 3
            //var categoryProducts = from p in ProductList
            //                       group p by p.Category into g
            //                       select new { g.Key, Count = g.Count() };
            //foreach (var g in categoryProducts)
            //    Console.WriteLine($"{g.Key} -> {g.Count}"); 
            #endregion
            #region Problem 4
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //Console.WriteLine("Total of arr: " + arr.Sum()); 
            #endregion
            #region Problem 5 to 8
                //string[] words = File.ReadAllLines("dictionary_english.txt");
                //Console.WriteLine("Total chars: " + words.Sum(w => w.Length));
                //Console.WriteLine("Shortest word length: " + words.Min(w => w.Length));
                //Console.WriteLine("Longest word length: " + words.Max(w => w.Length));
                //Console.WriteLine("Average word length: " + words.Average(w => w.Length));
            
            #endregion
            #region Problem 9
            //var stockByCategory = from p in ProductList
            //                      group p by p.Category into g
            //                      select new { g.Key, TotalStock = g.Sum(p => p.UnitsInStock) };
            //foreach (var g in stockByCategory)
            //    Console.WriteLine($"{g.Key} -> {g.TotalStock}");
            #endregion
            #region Problem 10
            //var cheapestByCategory = from p in ProductList
            //                         group p by p.Category into g
            //                         select new { g.Key, Min = g.Min(p => p.UnitPrice) };
            #endregion
            #region Problem 11
            //var cheapestProducts = from p in ProductList
            //                       group p by p.Category into g
            //                       let minPrice = g.Min(p => p.UnitPrice)
            //                       from p2 in g
            //                       where p2.UnitPrice == minPrice
            //                       select p2;
            #endregion
            #region Problem 12
            //var mostExpensiveByCategory = from p in ProductList
            //                              group p by p.Category into g
            //                              select new { g.Key, Max = g.Max(p => p.UnitPrice) };
            #endregion
            #region Problem 13
            //var expensiveProducts = from p in ProductList
            //                        group p by p.Category into g
            //                        let maxPrice = g.Max(p => p.UnitPrice)
            //                        from p2 in g
            //                        where p2.UnitPrice == maxPrice
            //                        select p2;
            #endregion
            #region Problem 14
            //var avgPriceByCategory = from p in ProductList
            //                         group p by p.Category into g
            //                         select new { g.Key, Avg = g.Average(p => p.UnitPrice) }; 
            #endregion
            #endregion

            #region LINQ – Ordering Operators
            //string[] arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };


            #region Problem 1
            //foreach (var p in ProductList.OrderBy(p => p.ProductName))
            //    Console.WriteLine(p); 
            #endregion
            #region Problem 2
            //foreach (var w in arr2.OrderBy(s => s, StringComparer.OrdinalIgnoreCase))
            //    Console.WriteLine(w);

            #endregion
            #region Problem 3
            //foreach (var p in ProductList.OrderByDescending(p => p.UnitsInStock))
            //    Console.WriteLine(p);
            #endregion
            #region Problem 4
            //foreach (var d in digits.OrderBy(d => d.Length).ThenBy(d => d))
            //    Console.WriteLine(d);
            #endregion;
            #region Problem 5
            //foreach (var w in arr2.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase))
            //        Console.WriteLine(w);
            #endregion
            #region Problem 6
            //foreach (var p in ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice))
            //    Console.WriteLine(p);
            #endregion
            #region Problem 7
            //foreach (var w in arr2.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase))
            //    Console.WriteLine(w);
            #endregion
            #region Problem 8
            //foreach (var d in digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse())
            //    Console.WriteLine(d); 
            #endregion
            #endregion

            #region LINQ – Transformation Operators
            #region Problem 1
            //foreach (var name in ProductList.Select(p => p.ProductName))
            //    Console.WriteLine(name);
            #endregion
            #region Problem 2
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //foreach (var w in words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() }))
            //    Console.WriteLine($"{w.Upper} / {w.Lower}");
            #endregion
            #region Problem 3
            //foreach (var info in ProductList.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category }))
            //    Console.WriteLine($"{info.ProductName}, {info.Price}, {info.Category}");
            #endregion
            #region Problem 4
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var matches = arr.Select((num, index) => new { num, index })
            //                 .Where(x => x.num == x.index);
            //foreach (var m in matches)
            //    Console.WriteLine($"Num={m.num}, Index={m.index}");
            #endregion
            #region Problem 5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { a, b };
            //foreach (var p in pairs)
            //    Console.WriteLine($"{p.a},{p.b}");
            #endregion
            #region Problem 6
            //var smallOrders = from c in CustomerList
            //                  from o in c.Orders
            //                  where o.Total < 500
            //                  select o;
            //foreach (var o in smallOrders)
            //    Console.WriteLine(o);
    #endregion;
            #region Problem 7
            // var recentOrders = from c in CustomerList
            //               from o in c.Orders
            //               where o.OrderDate.Year >= 1998
            //               select o;
            //foreach (var o in recentOrders)
            //    Console.WriteLine(o); 
            #endregion
            #endregion

        }
    }
}
