using linq;
using static linq.ListGenerator;
namespace linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Restriction Operators

            #region 1. Find all products that are out of stock.
            //var result = ProductList
            //                      .Where(p => p.UnitsInStock == 0);

            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion

            #region 2. Find all products that are in stock and cost more than 3.00 per unit

            //var result = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);

            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion

            #region 3. Returns digits whose name is shorter than their value
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var shortDigits = Arr
            //    .Select((name, index) => new { Name = name, Value = index })
            //    .Where(x => x.Name.Length < x.Value)
            //    .Select(x => x.Name);

            //foreach (var d in shortDigits)
            //    Console.WriteLine(d);

            #endregion


            #endregion


            #region Ordering Operators


            #region 1. Sort a list of products by name
            //var result = ProductList.OrderBy(p => p.ProductName);

            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion

            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in result)
            //    Console.WriteLine(w);

            #endregion

            #region 3. Sort products by units in stock (highest → lowest)
            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion

            #region 4. Sort digits by length then alphabetically
            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits.OrderBy(d => d.Length).ThenBy(d => d);

            //foreach (var d in result)
            //    Console.WriteLine(d);

            #endregion

            #region 5. Sort words by length then case-insensitive
            //string[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr2.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in result)
            //    Console.WriteLine(w);

            #endregion

            #region 6. Sort products by category then by price (desc)
            //var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var p in result)
            //    Console.WriteLine(p);

            #endregion

            #region 7. Sort words by length then case-insensitive descending
            //string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr3.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in result)
            //    Console.WriteLine(w);

            #endregion


            #region 8. Digits whose 2nd letter = 'i', reversed order
            //string[] Arr4 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr4.Where(d => d.Length > 1 && d[1] == 'i').Reverse();

            //foreach (var d in result)
            //    Console.WriteLine(d);

            #endregion



            #endregion


            #region Transformation Operators


            #region  1. Return a sequence of just the names of a list of products.
            //var result = ProductList.Select(p => p.ProductName);

            //foreach (var name in result)
            //    Console.WriteLine(name);

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = words.Select(w => new
            //{
            //    Upper = w.ToUpper(),
            //    Lower = w.ToLower()
            //});

            //foreach (var w in result)
            //    Console.WriteLine($"Upper: {w.Upper}, Lower: {w.Lower}");

            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var result = ProductList
            //                  .Select(p => new
            //                  { 
            //                      p.ProductName,
            //                      p.Category,
            //                      Price = p.UnitPrice
            //                  });

            //foreach (var p in result)
            //    Console.WriteLine($"Name: {p.ProductName}, Category: {p.Category}, Price: {p.Price}");

            #endregion

            #region 4.  Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr
            //    .Select((num, index) => new
            //    {
            //        Number = num,
            //        InPlace = (num == index)
            //    });

            //foreach (var item in result)
            //    Console.WriteLine($"{item.Number}:\t{item.InPlace}");

            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result =
            //    from a in numbersA
            //    from b in numbersB
            //    where a < b
            //    select new { A = a, B = b };

            //foreach (var pair in result)
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");

            #endregion

            #region 6. Select all orders where the order total is less than 500.00.
            //        var result =
            //from c in CustomerList
            //from o in c.Orders
            //where o.Total < 500.00M
            //select new
            //{
            //    c.CustomerID,
            //    o.OrderID,
            //    o.Total
            //};

            //        foreach (var order in result)
            //            Console.WriteLine($"Customer: {order.CustomerID}, OrderID: {order.OrderID}, Total: {order.Total}");

            #endregion

            #region 7. Select all orders where the order was made in 1998 or later.
    //        var result =
    //from c in CustomerList
    //from o in c.Orders
    //where o.OrderDate >= new DateTime(1998, 1, 1)
    //select new
    //{
    //    c.CustomerID,
    //    o.OrderID,
    //    o.OrderDate
    //};

    //        foreach (var order in result)
    //            Console.WriteLine($"Customer: {order.CustomerID}, OrderID: {order.OrderID}, Date: {order.OrderDate:d}");

            #endregion


            #endregion

             
        }
    }
}
