using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class Product
	{
        public Product(string name, double price, int count)
        {
            Name = name;
            Price = price;
            Count = count;
        }

        public string Name { get; set; }
		public double Price { get; set; }
		public int Count { get; set; }

	}
    public class ProductService
    {
        public Product[] Products;
        public double ProductLimit;
        public int TotalIncome;

        public ProductService(int limit)
        {
            ProductLimit = limit;
            Products = new Product[0];
        }
        public void AddProduct(Product product)
        {
            if (Products.Length >= ProductLimit)
            {
                Console.WriteLine("Limit zapolnin!");
                return;
            }

            foreach (var item in Products)
            {
                if (item.Name.ToLower() == product.Name.ToLower())
                {
                    Console.WriteLine("Uje est producti s takim nazvaniem!");
                    return;
                }
            }

            Array.Resize(ref Products, Products.Length + 1);
            Products[Products.Length - 1] = product;
            Console.WriteLine("Product dobavlen");
        }

        public void SellProduct(string name)
        {
            SellProduct(name, TotalIncome);
        }

        public void SellProduct(string name, double totalIncome)
        {
            foreach (var item in Products)
            {
                if (item.Name.ToLower() == name.ToLower())
                {
                    if (item.Count > 0)
                    {
                        item.Count--;
                        totalIncome += item.Price;
                        Console.WriteLine("✅ Product prodan");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Product ne ostalsya");
                        return;
                    }
                }
            }

            Console.WriteLine("Net takoqo producta");
        }

        public void ShowProducts()
        {
            if (Products.Length == 0)
            {
                Console.WriteLine("Tovara net");
                return;
            }

            Console.WriteLine(" Producti:");
            foreach (var item in Products)
            {
                Console.WriteLine($"Nazvanie: {item.Name} | Cena: {item.Price} | Kolicestvo: {item.Count}");
            }
        }
    }
}

