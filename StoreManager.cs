using System;
using System.Collections.Generic;
using System.Linq;

namespace theBodegaApp
{
    public class StoreManager
    {
        private List<Product> _products;

        private List<Customer> _customers;

        // kund, inloggad just nu
        public Customer CurrentCustomer { get; private set; }

        // enkel klass som håller koll på produkt och antal
        public class BasketItem
        {
            public Product Product { get; }
            public int Quantity { get; set; }
            public decimal ItemTotal => Product.Price * Quantity;

            public BasketItem(Product product, int quantity)
            {
                Product = product;
                Quantity = quantity;
            }
        }

        // intierar StoreManager constructor för att sköta drift och "serva" kunder
        public StoreManager()
        {
            _products = new List<Product>();
            _customers = new List<Customer>();
            CurrentCustomer = null;
        }

        // kundrelaterade funktioner
        public Customer FindCustomer(string name, string password)
        {
            foreach (Customer customer in _customers)
            {
                if (customer.Name == name && customer.VerifyPassword(password))
                {
                    return customer;
                }
            }
            throw new InvalidOperationException("No match found for name or password.");
        }
        public void AddCustomer(Customer customer)
        {
            foreach (Customer existingCustomer in _customers)
            {
                if (existingCustomer.Name == customer.Name)
                {
                    throw new InvalidOperationException("Name unavailable. Choose another one.");
                }
            }
            _customers.Add(customer);
        }

        public Customer LoginCustomer(string name, string password)
        {
            Customer customer = FindCustomer(name, password);
            CurrentCustomer = customer;
            return customer;
        }

        public Customer RegisterCustomer(string name, string password)
        {
            Customer newCustomer = new Customer(name, password);
            AddCustomer(newCustomer);
            CurrentCustomer = newCustomer;
            return newCustomer;
        }

        public void LogoutCustomer()
        {
            CurrentCustomer = null;
        }

        
        // produktfunktioner
        public void InitializeProducts()
        {
            _products.Add(new Product("The Bodega Sandwich", "Never not delicious, irregardless of age", "Food", 5.99m));
            _products.Add(new Product("Oatmeal", "\"Still holding on to that New Year's resolution?\"", "Food", 3.49m));

            _products.Add(new Product("Brown Soda", "A classic flavor", "Soda", 1.99m));
            _products.Add(new Product("Purple Soda", "Obvious grape-flavor and fizz", "Soda", 1.99m));
            _products.Add(new Product("Red Robin Energy", "The only choice of real MVPs", "Soda", 2.29m));

            _products.Add(new Product("Chocolate Bar", "You know exactly what you get", "Sweets", 2.49m));
            _products.Add(new Product("Health Bar", "A boring,  healthy alternative without any taste", "Sweets", 3.99m));
        }

        // Ankans brorsöner
        public void InitializeCustomers()
        {
            AddCustomer(new Customer("Knatte", "123"));
            AddCustomer(new Customer("Fnatte", "321"));
            AddCustomer(new Customer("Tjatte", "213"));
        }


        public List<Product> GetProductsByCategory(string category)
        {
            List<Product> categoryProducts = new List<Product>();

            foreach (Product product in _products)
            {
                if (product.Category == category)
                {
                    categoryProducts.Add(product);
                }
            }

            return categoryProducts;
        }
        
        public void AddToBasket(Product product)
        {
            if (CurrentCustomer == null)
            {
                throw new InvalidOperationException("No customer signed in. Log in to retrieve basket.");
            }

            CurrentCustomer.AddToBasket(product);
        }
        public void ClearBasket()
        {
            if (CurrentCustomer == null)
            {
                throw new InvalidOperationException("No customer signed in. Log in to empty basket.");
            }

            CurrentCustomer.ClearBasket();
        }

        // komparativ hjälpmetod för att hålla ihop lika med lika för snyggare sammanställning
        private bool ProductsMatch(Product a, Product b)
        {
            return a.Name == b.Name && a.Category == b.Category && a.Price == b.Price;
        }

        // summera vad som finns i kundkorg
        public List<BasketItem> GetBasketSummary()
        {
            if (CurrentCustomer == null)
            {
                throw new InvalidOperationException("No customer signed in. Log in to get basket summary.");
            }

            List<BasketItem> summary = new List<BasketItem>();

            foreach (Product product in CurrentCustomer.Basket)
            {
                bool found = false;

                for (int i = 0; i < summary.Count; i++)
                {
                    if (ProductsMatch(summary[i].Product, product))
                    {
                        summary[i].Quantity++;
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    summary.Add(new BasketItem(product, 1));
                }
            }

            return summary;
        }
        
        // checkout time
        public decimal CalculatebasketTotal()
        {
            if (CurrentCustomer == null)
            {
                throw new InvalidOperationException("No customer signed in. Log back in to retrieve basket and checkout");
            }

            decimal total = 0;

            foreach (Product product in CurrentCustomer.Basket)
            {
                total += product.Price;
            }

            return total;
        }
    }
}
