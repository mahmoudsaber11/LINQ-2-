using ConsoleApp1322;
using System.Collections.Generic;

namespace LINQ_2_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ - Set Operators
            //Q1
            //var uniqueCategory = ListGenerator.ProjectList
            //    .Distinct()
            //    .Select(x => x.Name);
            //foreach (var category in uniqueCategory)
            //{
            //    Console.WriteLine(category);
            //}

            //Q2
            //var productFirstLetters = ListGenerator.ProjectList
            //    .Select(p => p.Name[0]);
            //var customerFirstLetters = ListGenerator.CustomerList
            //    .Select(c => c.Name[0]);
            //var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters);
            //foreach (var item in uniqueFirstLetters)
            //{
            //    Console.WriteLine(item);
            //}

            //Q3
            //var productFirstLetters = ListGenerator.ProjectList
            //    .Select(x => x.Name[0]);
            //foreach (var product in productFirstLetters)
            //{
            //    Console.WriteLine(product);
            //}
            //Console.WriteLine();
            //var customerFirstLetters = ListGenerator.CustomerList
            //    .Select(c => c.Name[0]);

            //foreach (var customer in customerFirstLetters)
            //{
            //    Console.WriteLine(customer);
            //}
            //Console.WriteLine("-------------");

            //var commonFirstLetters = productFirstLetters.Intersect(customerFirstLetters);
            //foreach (var common in commonFirstLetters)
            //{
            //    Console.WriteLine(common);
            //}

            //Q4
            //var productFirstLetters = ListGenerator.ProjectList
            //    .Select(x => x.Name[0]);
            //var customerFirstLetters = ListGenerator.CustomerList
            //    .Select(c => c.Name[0]);
            //var productOnlyLetters = productFirstLetters.Except(customerFirstLetters);
            //foreach (var product in productOnlyLetters)
            //{
            //    Console.WriteLine(product);
            //}

            //Q5
            //var productLast3 = ListGenerator.ProjectList
            //    .Select(p => p.Name.Length >= 3 ? p.Name[^3..] : p.Name);

            //var customerLast3 = ListGenerator.CustomerList
            //    .Select(c => c.Name.Length >= 3 ? c.Name[^3..] : c.Name);
            //var allLast3 = productLast3.Concat(customerLast3);
            //foreach (var item in allLast3)
            //{
            //    Console.WriteLine(item);
            //}

            //LINQ - Partitioning Operators
            //Q1
            //var first3Orders = ListGenerator.CustomerList
            //    .Where(c => c.City == "Berlin")
            //    .SelectMany(c => c.Orders)
            //    .Take(3);

            //foreach (var item in first3Orders)
            //{
            //    Console.WriteLine(item);
            //}

            //Q2
            //var result = ListGenerator.CustomerList
            //    .Where(c => c.City == "México D.F.")
            //    .Skip(2);

            //foreach (var c in result)
            //{
            //    Console.WriteLine(c);
            //}

            //Q3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var num = numbers.TakeWhile((num , Index)=> num >= Index);
            //foreach(var n in num)
            //{
            //    Console.WriteLine(n);
            //}

            //Q4
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var num = numbers.SkipWhile(n => n % 3 != 0);
            //foreach(var n in num)
            //{
            //    Console.WriteLine(n);
            //}

            //Q5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var num = numbers.SkipWhile((n, index) => n >= index);
            //foreach (var n in num)
            //{
            //    Console.WriteLine(n);
            //}

            //LINQ - Quantifiers
            //Q1
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var containsEi = words.Any(w => w.Contains("ei"));
            //Console.WriteLine(containsEi);

            //Q2
            //var result = ListGenerator.ProductList
            //    .Where(p => p.UnitsInStock ==0)
            //    .GroupBy(c => c.Category);

            //Q3
            //var result = ListGenerator.ProductList
            //    .Where(p => p.UnitsInStock > 0)
            //    .GroupBy(c => c.Category);


            //foreach(var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //}

            //LINQ – Grouping Operators
            //Q1
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var grouped = numbers.GroupBy(n => n % 5);

            //foreach(var num in grouped)
            //{
            //    Console.WriteLine(num.Key);
            //    foreach(var g in num)
            //    {
            //        Console.WriteLine(g);
            //    }
            //}

            
        }
    }
    }

