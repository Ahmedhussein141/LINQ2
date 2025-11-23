namespace AssignmentLINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Assignment LINQ 02 

            #region Element Operators

            #region 1. Get first Product out of Stock
            //var result = ProductsList.First(P => P.UnitsInStock == 0);
            //Console.WriteLine(result);
            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //var result = ProductsList.FirstOrDefault(P => P.UnitPrice > 1000);
            //Console.WriteLine(result);
            #endregion

            #region 3. Retrieve the second number greater than 5

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Where(E => E > 5).ElementAt(1);
            //Console.WriteLine(result);

            #endregion
            #endregion

            #region Aggregate Operators
            #region 1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Count(E => E % 2 == 1);
            //Console.WriteLine(result);
            #endregion

            #region 2. Return a list of customers and how many orders each has.
            //var result = CustomersList.Select(C => new
            //{
            //    C.CustomerName,
            //    Count = C.Orders.Count(),
            //});
            #endregion

            #region 3. Return a list of categories and how many products each has
            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Select(p => new { Category = p.Key, Count = p.Count() });
            #endregion

            #region 4. Get the total of the numbers in an array.

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum();
            //Console.WriteLine(result);

            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var words = File.ReadAllLines("dictionary_english (2).txt");
            //var result = words.Sum(E => E.Length);
            //Console.WriteLine(result);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english (2).txt");
            //var result = words.Min(w => w.Length);
            //Console.WriteLine(result);

            #endregion


            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english (2).txt");
            //var result = words.Max(w => w.Length);
            //Console.WriteLine(result);

            #endregion


            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english (2).txt");
            //var result = words.Average(W => W.Length);
            //Console.WriteLine(result);

            #endregion


            #region 9. Get the total units in stock for each product category.
            //var result = ProductsList
            // .GroupBy(P => P.Category)
            //.Select(PCG => new { Category = PCG.Key, Total = PCG.Sum(P => P.UnitsInStock) });

            #endregion


            #region 10. Get the cheapest price among each category's products
            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Select(PCG => new
            //    {
            //        Category = PCG.Key,
            //        MinimumPrice = PCG.Min(P => P.UnitPrice),
            //    });
            #endregion


            #region 11. Get the products with the cheapest price in each category (Use Let)
            //var result =
            //    from P in ProductsList
            //    group P by P.Category into PCG
            //    let cheapest = PCG.MinBy(p => p.UnitPrice)
            //    select cheapest;
            #endregion


            #region 12. Get the most expensive price among each category's products.
            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Select(PCG => new { Category = PCG.Key, Max = PCG.Max(P => P.UnitPrice) });
            #endregion


            #region 13. Get the products with the most expensive price in each category.
            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Select(PCG => new { Catgeory = PCG.Key, Max = PCG.MaxBy(P => P.UnitPrice) });
            #endregion


            #region 14. Get the average price of each category's products.
            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Select(PCG => new { Catgeory = PCG.Key, Average = PCG.Average(P => P.UnitPrice) });
            #endregion

            #endregion


            #region Set Operators
            #region 1. Find the unique Category names from Product List
            //var result = ProductsList.Select(P => P.Category).Distinct();

            #endregion

            #region 2. Produce a Sequence containing the unique first letter from both product and customer names.
            //var seq01 = ProductsList.Select(P => P.ProductName[0]); // a-m
            //var seq02 = CustomersList.Select(C => C.CustomerName[0]); //h-z

            //var result = seq01.Union(seq02);

            #endregion

            #region 3. Create one sequence that contains the common first letter from both product and customer names.
            //var seq01 = ProductsList.Select(P => P.ProductName[0]);
            //var seq02 = CustomersList.Select(C => C.CustomerName[0]);

            //var result = seq01.Intersect(seq02);

            #endregion

            #region 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            //var seq01 = ProductsList.Select(P => P.ProductName[0]);
            //var seq02 = CustomersList.Select(C => C.CustomerName[0]);

            //var result = seq01.Except(seq02);

            #endregion

            #region 5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            //var seq01 = ProductsList.Select(P => P.ProductName[^3..]);
            //var seq02 = CustomersList.Select(C => C.CustomerName[^3..]);

            //var result = seq01.Concat(seq02);
            #endregion
            #endregion

            #region Partioning Operators
            #region 1. Get the first 3 orders from customers in Washington
            //var result = CustomersList
            //    .Where(C => C.Region == "WA")
            //    .SelectMany(C => C.Orders)
            //    .Take(3);
            #endregion

            #region 2. Get all but the first 2 orders from customers in Washington.
            //var result = CustomersList
            //    .Where(C => C.Region == "WA")
            //    .SelectMany(C => C.Orders)
            //    .Skip(2);
            #endregion

            #region 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((n, i) => n > i);

            #endregion

            #region 4.Get the elements of the array starting from the first element divisible by 3.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile(n => n % 3 != 0);

            #endregion

            #region 5. Get the elements of the array starting from the first element less than its position.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile((n, i) => n > i).Skip(1);

            #endregion
            #endregion

            #region Quantifiers

            #region 1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.

            //var wordsToReadFromFile = File.ReadAllLines("dictionary_english (2).txt");
            //var result = wordsToReadFromFile.Any(W => W.ToLower().Contains("ei"));
            //Console.WriteLine(result);
            #endregion

            #region 2. Return a grouped a list of products only for categories that have at least one product that is out of stock.

            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Where(Pc => Pc.Any(P => P.UnitsInStock == 0))
            //    .Select(P => P);

            #endregion

            #region 3. Return a grouped a list of products only for categories that have all of their products in stock.
            //var result = ProductsList
            //    .GroupBy(P => P.Category)
            //    .Where(C => C.All(P => P.UnitsInStock != 0))
            //    .Select(P => P);

            #endregion
            #endregion

            #region Grouping Operators

            #region 1.Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new List<int>
            //{ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10,  11, 12, 13, 14, 15,};

            //var result = numbers.GroupBy(N => N % 5);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Numbers with reminder {group.Key} when divided by 5");
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item);
            //    }
            //}
            #endregion

            #region 2.Uses group by to partition a list of words by their first letter.Use dictionary_english.txt for Input
            //var wordsToReadFromFile = File.ReadAllLines("dictionary_english (2).txt");

            //var result = wordsToReadFromFile.GroupBy(w => w[0]);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Words grouped By{group.Key}");

            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}
            #endregion

            #region 3.Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var result = Arr.GroupBy(w => w.Trim(), new EqualityComparer());

            //foreach (var group in result)
            //{
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item.Trim());
            //    }
            //}
            #endregion
            #endregion
            #endregion
        }
    }
}
