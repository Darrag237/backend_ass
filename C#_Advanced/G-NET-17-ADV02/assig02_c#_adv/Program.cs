namespace assig02_c__adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
Q1
public static List<Product> SearchProducts(
    List<Product> products,
    Func<Product, bool> filter)
{
    List<Product> result = new();

    foreach (var product in products)
    {
        if (filter(product))
            result.Add(product);
    }

    return result;
}

var electronics = SearchProducts(catalog,
    p => p.Category == "Electronics");

var under50 = SearchProducts(catalog,
    p => p.Price < 50);

var inStock = SearchProducts(catalog,
    p => p.Stock > 0);

var clothingUnder100 = SearchProducts(catalog,
    p => p.Category == "Clothing" && p.Price < 100);

----------------

Q2
public static void PrintReport(
    List<Product> products,
    Action<Product> action)
{
    foreach (var product in products)
    {
        action(product);
    }
}

PrintReport(catalog,
    p => Console.WriteLine($"{p.Name} - ${p.Price}"));

PrintReport(catalog,
    p => Console.WriteLine(
        $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

----------------

Q3
public static List<TResult> TransformProducts<TResult>(
    List<Product> products,
    Func<Product, TResult> transform)
{
    List<TResult> result = new();

    foreach (var product in products)
    {
        result.Add(transform(product));
    }

    return result;
}

var summary = TransformProducts(
    catalog,
    p => $"{p.Name} (${p.Price})");

foreach (var item in summary)
{
    Console.WriteLine(item);
}

var labels = TransformProducts(
    catalog,
    p => p.Price > 100 ? "Expensive!" : "Affordable");

for (int i = 0; i < catalog.Count; i++)
{
    Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
}

----------------

Q4
public static List<Product> FilterProducts(
    List<Product> products,
    Predicate<Product> predicate)
{
    List<Product> result = new();

    foreach (var product in products)
    {
        if (predicate(product))
            result.Add(product);
    }

    return result;
}

var lowStockProducts = FilterProducts(
    catalog,
    p => p.Stock < 20);

foreach (var product in lowStockProducts)
{
    Console.WriteLine(
        $"[LOW STOCK] {product.Name}: only {product.Stock} left!");
}

*/
        }
    }
}
