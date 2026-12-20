using System.Collections;
using System.Xml.Linq;

namespace Assigment_session_2_advanced
{
    internal class Program
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter) {
            List<Product> result = new();
            if (products == null || products.Count == 0 || filter == null) return result;
            foreach (Product product in products) {
                if(filter(product)) result.Add(product);
            }
            return result;
        }
        public static void PrintList(List<Product> products) {
            if (products != null && products.Count != 0)
            {
                foreach (Product product in products)
                {
                    Console.WriteLine($"{product.Name} - {product.Price:C0} (Stock:{product.Stock})");
                }
            }    
        }
        public static void PrintReport(List<Product> products, Action<Product>action)
        {
            if (products != null && products.Count != 0 && action!= null)
            {
                products.ForEach(action);
            }


        }
        public static List<string> TransformProducts(List<Product> products, Func<Product,string> f) 
        {
            List<string> result = new();
            if (products != null && products.Count != 0 && f != null)
            {
                foreach (Product product in products)
                {
                     result.Add(f(product)); 
                }
            }
            return result;

        }
        public  static void PrintTransform(List<string> list)
        {
            if (list != null && list.Count != 0)
            {
                foreach(string product in list)
                {
                    Console.WriteLine(product);
                }
            }

        } 
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> p) 
        {
            List<Product> result = new();
            if (products != null && products.Count != 0 && p != null)
            {
                result = products.FindAll(p);
            }
            return result;
        }
        public static void PrintLowStock(List<Product> products)
        {
            foreach(Product product in products)
            {
                Console.WriteLine($" [LOW STOCK] {product.Name}: only {product.Stock} left!");
            }

            
        }

        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };


            #region Smart Product Search
            Console.WriteLine($"---Electronics---");
            List<Product> elctronics = SearchProducts(catalog, n => n.Category == "Electronics");
            PrintList(elctronics);

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"---Under $50---");
            List<Product> under50 = SearchProducts(catalog, n => n.Price < 50);
            PrintList(under50);

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"---In Stock---");
            List<Product> instock = SearchProducts(catalog, n => n.Stock > 0);
            PrintList(instock);

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"---Clothing Under $100---");
            List<Product> clothingUnder100 = SearchProducts(catalog, n => n.Category == "Clothing" && n.Price < 100);
            PrintList(clothingUnder100);

            Console.WriteLine();
            Console.WriteLine();

            #endregion

            #region Custom Report Generator
            Console.WriteLine($"---Short Report---");
            Console.WriteLine();
            PrintReport(catalog, n => Console.WriteLine($"{n.Name} - {n.Price:C0}"));

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"---Detailed Report---");
            Console.WriteLine();
            PrintReport(catalog, n => Console.WriteLine($"[{n.Category}]{n.Name} | price: {n.Price:C0} | Stock: {n.Stock}"));

            Console.WriteLine();
            Console.WriteLine();


            #endregion

            #region Transform Products
            Console.WriteLine($"---Summary List ---");
            Console.WriteLine();
            List<string> resulte = TransformProducts(catalog, n => $"{n.Name}({n.Price:C0})");
            PrintTransform(resulte);

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine($"---Price Label---");
            List<string> r2 = TransformProducts(catalog, n =>
            {
                if (n.Price > 100) { return $"{n.Name} : Expensive!"; }
                else { return $"{n.Name} : Affordable"; }
            });
            PrintTransform(r2);

            Console.WriteLine();
            Console.WriteLine();


            #endregion

            #region Filter Products
            Console.WriteLine($"---Low-Stock Alert---");
            Console.WriteLine();
            List<Product> Products = FilterProducts(catalog, n => n.Stock < 20);
            PrintLowStock(Products);
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine();

            #endregion

            #region Submission Guidelines
            // SearchProducts: // Uses Func<Product, bool> to pass a flexible filter condition that returns true/false.

            // PrintReport: // Uses Action<Product> because printing each product performs an action and returns nothing.

            // TransformProducts: // Uses Func<Product, string> because it maps each Product to a formatted string.

            //FilterProducts: // Uses Predicate<Product> as a built-in delegate for matching products against a condition.
            #endregion




        }
    }
}
