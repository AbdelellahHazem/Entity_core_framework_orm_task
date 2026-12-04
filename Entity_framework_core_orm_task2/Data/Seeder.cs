using Entity_framework_core_orm_task2.Models;

namespace Entity_framework_core_orm_task2.DataAccess
{
    public static class Seeder
    {
        public static void Seed(SalesDBContext context)
        {
            // Don't seed twice
            if (context.Sales.Any()) return;

            var random = new Random();

         
            var products = new List<Product>();
            for (int i = 1; i <= 10; i++)
            {
                products.Add(new Product
                {
                    Name = $"Product {i}",
                    Quantity = Math.Round(random.NextDouble() * 100, 2),
                    Price = Math.Round((decimal)(random.NextDouble() * 500 + 1), 2)
                });
            }

            
            var customers = new List<Customer>();
            for (int i = 1; i <= 10; i++)
            {
                customers.Add(new Customer
                {
                    Name = $"Customer {i}",
                    Email = $"customer{i}@example.com",
                    CreditCardNumber = random.NextInt64(1000_0000_0000_0000, 9999_9999_9999_9999).ToString()
                });
            }

           
            var stores = new List<Store>();
            for (int i = 1; i <= 5; i++)
            {
                stores.Add(new Store { Name = $"Store {i}" });
            }

            context.Products.AddRange(products);
            context.Customers.AddRange(customers);
            context.Stores.AddRange(stores);
            context.SaveChanges();   // Ids are generated here

            
            var sales = new List<Sale>();
            for (int i = 0; i < 30; i++)
            {
                sales.Add(new Sale
                {
                    Date = DateTime.Now.AddDays(-random.Next(0, 365)),
                    ProductId = products[random.Next(products.Count)].ProductId,
                    CustomerId = customers[random.Next(customers.Count)].CustomerId,
                    StoreId = stores[random.Next(stores.Count)].StoreId
                });
            }

            context.Sales.AddRange(sales);
            context.SaveChanges();
        }
    }
}