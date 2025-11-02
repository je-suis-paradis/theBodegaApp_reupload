using System;

namespace theBodegaApp
{

    public class Product
    {

        public string Name { get; }
        public string Description { get; }
        public string Category { get; }
        public decimal Price { get; }

        public Product(string name, string description, string category, decimal price)
        {
            if (name == null)
            {
                throw new ArgumentException("All items need names.");
            }

            if (name == "")
            {
                throw new ArgumentException("Name cannot be left empty.");
            }

            if (description == null)
            {
                throw new ArgumentException("This item has no additional information.");
            }

            if (category == null)
            {
                throw new ArgumentException("Please, add item to category.");
            }

            if (category == "")
            {
                throw new ArgumentException("Mandatory information, please add item to category.");
            }

            if (price < 0)
            {
                throw new ArgumentException("Price cannot be negative (that would be like us paying the customer.");
            }

            Name = name;
            Description = description;
            Category = category;
            Price = price;
        }
    }
}
