namespace G_NET_17_LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
Q1
var top3 = ProductList
    .OrderByDescending(p => p.UnitPrice)
    .Take(3);

----------------

Q2
var page2 = ProductList
    .Skip(5)
    .Take(5);

----------------

Q3
var products = ProductList
    .OrderBy(p => p.UnitPrice)
    .TakeWhile(p => p.UnitPrice < 25);

----------------

Q4
bool allSeafoodInStock = ProductList
    .Where(p => p.Category == "Seafood")
    .All(p => p.UnitsInStock > 0);

----------------

Q5
int[] ids = { 3, 9, 13, 18 };

bool contains9 = ids.Contains(9);

----------------

Q6
var groups = ProductList
    .GroupBy(p => p.Category);

foreach (var group in groups)
{
    Console.WriteLine($"{group.Key} : {group.Count()}");
}

----------------

Q7
var result = ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        Products = g.Select(p => p.ProductName)
    });

----------------

Q8
var categories = ProductList
    .GroupBy(p => p.Category)
    .Where(g => g.Count() > 3)
    .Select(g => g.Key);

----------------

Q9
var customerGroups =
    from c in CustomersList
    group c by c.Country into g
    select new
    {
        Country = g.Key,
        Count = g.Count(),
        TotalOrderValue =
            g.SelectMany(c => c.Orders)
             .Sum(o => o.Total)
    };

----------------

Q10
int totalStock = ProductList
    .Sum(p => p.UnitsInStock);

----------------

Q11
var cheapest = ProductList
    .Min(p => p.UnitPrice);

var mostExpensive = ProductList
    .Max(p => p.UnitPrice);

----------------

Q12
var categoriesList = ProductList
    .Select(p => p.Category)
    .Distinct();

----------------

Q13
int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
int[] setB = { 3, 6, 9, 12, 15, 13 };

var idsOnlyInA = setA.Except(setB);

----------------

Q14
string[] list1 = { "Germany", "France", "UK", "Spain" };
string[] list2 = { "france", "SPAIN", "Italy" };

var countries = list1.Except(
    list2,
    StringComparer.OrdinalIgnoreCase);

----------------

Q15
var productDictionary = ProductList
    .ToDictionary(p => p.ProductID);

var product = productDictionary[18];

Console.WriteLine(product.ProductName);

----------------

Q16
var firstProduct = ProductList
    .First(p => p.UnitPrice > 50);

----------------

Q17
var product = ProductList
    .FirstOrDefault(p => p.UnitPrice > 500);

----------------

Q18
var table = Enumerable.Range(1, 10)
    .Select(i => $"7 x {i} = {7 * i}");

----------------

Q19
var evenNumbers = Enumerable.Range(1, 30)
    .Where(n => n % 2 == 0);

----------------

Q20
var combined = ProductList
    .Select(p => p.ProductName)
    .Take(3)
    .Concat(
        CustomersList
        .Select(c => c.CompanyName)
        .Take(3));

----------------

Q21
var sales = ProductList
    .Zip(
        CustomersList,
        (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

*/
        }
    }
}
