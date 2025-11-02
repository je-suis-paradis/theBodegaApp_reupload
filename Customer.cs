using System;
using System.Collections.Generic;

namespace theBodegaApp
{

    public class Customer
    {

        private string _name;
        private string _password;

        public string Name
        {
            get { return _name; }
            private set { _name = value; }
        }

        public List<Product> Basket { get; private set; }

        public Customer(string name, string password)
        {
            if (name == null)
            {
                throw new ArgumentException("You need a name for your account.");
            }

            if (password == null)
            {
                throw new ArgumentException("Password required. Please submit password.");
            }

            Name = name;
            _password = password;
            Basket = new List<Product>();
        }

        public bool VerifyPassword(string password)
        {
            return _password == password;
        }
        public void AddToBasket(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product", "Cannot add a null product to the basket.");
            }

            Basket.Add(product);
        }
        public void ClearBasket()
        {
            Basket.Clear();
        }

        public override string ToString()
        {
            return $"Customer: {Name}, items in basket: {Basket.Count}.";
        }



    }
}
