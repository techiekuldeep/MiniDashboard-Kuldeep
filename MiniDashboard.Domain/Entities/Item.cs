using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDashboard.Domain.Entities
{
    // The core business object (Aggregate Root)
    public class Item
    {
        // Simple Entity Identifier
        public int Id { get; private set; }

        // Properties (Use private setters and enforce business rules via methods or the constructor)
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; } // Example property

        // Parameterless constructor for EF Core or deserialization
        protected Item() { }

        // Constructor to create a new Item, enforcing rules (Optional, but good DDD practice)
        public Item(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Item name cannot be empty.");

            Name = name;
            Description = description;
            Price = price;
        }

        // Behavior/Domain Logic: Method to update its own state
        public void UpdateDetails(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Item name cannot be empty.");

            Name = name;
            Description = description;
            Price = price;
        }
    }
}
