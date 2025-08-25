namespace DemoLinq1;

internal static class Program
{
    static void Main(string[] args)
    {
        var Productlist = ListGenerators.ProductList;

        #region LINQ - Restriction Operators

        #region q1
        //1.Find all products that are out of stock.

        //var result = Productlist.Where(p => p.UnitsInStock == 0);
        //result.Print();

        #endregion
        #region q2

        //2.Find all products that are in stock and cost more than 3.00 per unit.

        //var result1 = Productlist.Where(p => p.UnitPrice > 3M);
        //result1.Print();
        #endregion

        #endregion

        #region LINQ - Element Operators

        #region q1
        //1.Get first Product out of Stock
        //var OutOfStockProduct = Productlist.Where(product => product.UnitsInStock == 0).ToArray();
        //var firstOutOfStockProduct = OutOfStockProduct.First();
        //Console.WriteLine(firstOutOfStockProduct);
        #endregion
        #region q2
        //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

        //var firstOrDefaultProduct = Productlist.Where(product => product.UnitPrice > 1000M).FirstOrDefault();
        //Console.WriteLine(firstOrDefaultProduct == null ? "No match found" : firstOrDefaultProduct);


        #endregion
        #region q3
        //3.Retrieve the second number greater than 5

        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

        var secondGreaterThanFive = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();

        Console.WriteLine(secondGreaterThanFive);

        #endregion

        #endregion

    }
    static void Print<T>(this IEnumerable<T> Collection)
    {
        foreach (var item in Collection)
        {
            Console.WriteLine(item);
        }
    }
}

