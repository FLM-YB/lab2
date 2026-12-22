using System.Collections.Generic;
using System.Linq;

namespace _2laaaabaaa.patterns
{
    public interface IComponent
    {
        string Name { get; }
        decimal GetPrice();
    }

    public class Product : IComponent
    {
        public string Name { get; }
        public decimal Price { get; }
        public Product(string name, decimal price) { Name = name; Price = price; }
        public decimal GetPrice() => Price;
    }

    public class Box : IComponent
    {
        public string Name { get; }
        public List<IComponent> Children { get; } = new List<IComponent>();

        public Box(string name) { Name = name; }
        public void Add(IComponent component) => Children.Add(component);
        public decimal GetPrice() => Children.Sum(c => c.GetPrice());
    }
}