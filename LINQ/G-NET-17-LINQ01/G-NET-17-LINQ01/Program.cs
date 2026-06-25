namespace G_NET_17_LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Q1
            var seafoodProducts = ProductList
                .Where(p => p.Category == "Seafood");

            foreach (var product in seafoodProducts)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            }

            ----------------

            Q2
            var productNames = ProductList
                .Select(p => p.ProductName);

            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }

            ----------------

            Q3
            var sortedProducts = ProductList
                .OrderBy(p => p.UnitPrice);

            foreach (var product in sortedProducts)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            }

            ----------------

            Q4
            var productsBetween10And30 = ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var product in productsBetween10And30)
            {
                Console.WriteLine(product.ProductName);
            }

            ----------------

            Q5
            var condimentsInStock = ProductList
                .Where(p => p.Category == "Condiments" &&
                            p.UnitsInStock > 0);

            foreach (var product in condimentsInStock)
            {
                Console.WriteLine(product.ProductName);
            }

            ----------------

            Q6
            var productsInfo = ProductList
                .Select(p => new
                {
                    Name = p.ProductName,
                    Price = p.UnitPrice,
                    StockStatus = p.UnitsInStock > 0
                        ? "Available"
                        : "Out of Stock"
                });

            foreach (var item in productsInfo)
            {
                Console.WriteLine(
                    $"{item.Name} - {item.Price} - {item.StockStatus}");
            }

            ----------------

            Q7
            var productsWithPosition = ProductList
                .Select((p, index) => new
                {
                    Position = index + 1,
                    Name = p.ProductName
                });

            foreach (var item in productsWithPosition)
            {
                Console.WriteLine($"{item.Position}. {item.Name}");
            }

            ----------------

            Q8
            var sortedByCategoryAndPrice = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var product in sortedByCategoryAndPrice)
            {
                Console.WriteLine(
                    $"{product.Category} - {product.ProductName} - {product.UnitPrice}");
            }

            ----------------

            Q9
            var beverages = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var product in beverages)
            {
                Console.WriteLine(
                    $"{product.ProductName} - {product.UnitsInStock}");
            }

            ----------------

            Q10
            var orders =
                from customer in CustomersList
                from order in customer.Orders
                where order.OrderDate.Year >= 1997
                select new
                {
                    customer.CustomerID,
                    order.OrderDate
                };

            foreach (var item in orders)
            {
                Console.WriteLine(
                    $"{item.CustomerID} - {item.OrderDate}");
            }

            ----------------

            Q11
            ProductList
                .Select((p, index) => new
                {
                    Position = index + 1,
                    ProductName = p.ProductName
                })
                .ToList()
                .ForEach(x =>
                    Console.WriteLine($"{x.Position} - {x.ProductName}"));

            ----------------

            Q12
            string[] Arr =
            {
                "aPPLE",
                "AbAcUs",
                "bRaNcH",
                "BlUeBeRrY",
                "ClOvEr",
                "cHeRry"
            };

            var sortedWords = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w,
                    StringComparer.OrdinalIgnoreCase);

            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }

            ----------------

            Q13
            string[] digits =
            {
                "zero",
                "one",
                "two",
                "three",
                "four",
                "five",
                "six",
                "seven",
                "eight",
                "nine"
            };

            var result = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }

            */
        }
    }
}
