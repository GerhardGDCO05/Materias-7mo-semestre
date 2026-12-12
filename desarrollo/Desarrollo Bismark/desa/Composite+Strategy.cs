using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace PriceEngineDemo
{
    public interface IPriceComponent
    {
        decimal GetSubtotal();            
        string Print(int depth = 0);      
    }

    public sealed class Item : IPriceComponent
    {
        public string Name { get; }
        public decimal UnitPrice { get; }
        public int Qty { get; }

        public Item(string name, decimal unitPrice, int qty)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
            if (qty <= 0) throw new ArgumentOutOfRangeException(nameof(qty));
            Name = name;
            UnitPrice = unitPrice;
            Qty = qty;
        }

        public decimal GetSubtotal() => UnitPrice * Qty;

        public string Print(int depth = 0)
        {
            var indent = new string(' ', depth * 2);
            return $"{indent}- {Name} x{Qty}: {GetSubtotal().ToString("C", CultureInfo.InvariantCulture)}";
        }
    }

    /// <summary>
    /// Composite "seguro": solo Bundle maneja hijos.
    /// </summary>
    public sealed class Bundle : IPriceComponent
    {
        private readonly List<IPriceComponent> _children = new();

        public string Name { get; }
        public decimal PercentDiscount { get; }

        public Bundle(string name, decimal percentDiscount = 0m)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
            if (percentDiscount < 0m || percentDiscount > 1m) throw new ArgumentOutOfRangeException(nameof(percentDiscount), "Discount must be between 0 and 1");
            Name = name;
            PercentDiscount = percentDiscount;
        }

        public void Add(IPriceComponent child)
        {
            if (child is null) throw new ArgumentNullException(nameof(child));
            if (ReferenceEquals(child, this)) throw new InvalidOperationException("Cannot add a bundle to itself.");
            _children.Add(child);
        }

        public decimal GetSubtotal()
        {
            var sum = _children.Sum(c => c.GetSubtotal());
            return PercentDiscount > 0m ? sum * (1m - PercentDiscount) : sum;
        }

        public string Print(int depth = 0)
        {
            var indent = new string(' ', depth * 2);
            var subtotal = GetSubtotal().ToString("C", CultureInfo.InvariantCulture);
            var header = $"{indent}+ {Name} (desc {PercentDiscount:P0}) = {subtotal}";
            var lines = new List<string> { header };
            foreach (var c in _children)
                lines.Add(c.Print(depth + 1));
            return string.Join(Environment.NewLine, lines);
        }
    }

    public sealed class Order
    {
        public string Country { get; init; } = "US";
        public IPriceComponent Root { get; init; }

        public Order(string country, IPriceComponent root)
        {
            Country = country ?? "US";
            Root = root ?? throw new ArgumentNullException(nameof(root));
        }
    }


    public interface ITaxStrategy
    {
        bool AppliesTo(Order order);
        decimal Apply(decimal baseAmount, Order order);
    }

    public sealed class UsTaxStrategy : ITaxStrategy
    {
        public bool AppliesTo(Order order) => string.Equals(order.Country, "US", StringComparison.OrdinalIgnoreCase);
        public decimal Apply(decimal baseAmount, Order order) => baseAmount * 1.07m;
    }

    public sealed class FrTaxStrategy : ITaxStrategy
    {
        public bool AppliesTo(Order order) => string.Equals(order.Country, "FR", StringComparison.OrdinalIgnoreCase);
        public decimal Apply(decimal baseAmount, Order order) => baseAmount * 1.20m;
    }

    public sealed class ExportTaxStrategy : ITaxStrategy
    {
        public bool AppliesTo(Order order) => string.Equals(order.Country, "EXPORT", StringComparison.OrdinalIgnoreCase);
        public decimal Apply(decimal baseAmount, Order order) => baseAmount;
    }

    /// <summary>Null Object para fallback.</summary>
    public sealed class NoTaxStrategy : ITaxStrategy
    {
        public bool AppliesTo(Order order) => true;
        public decimal Apply(decimal baseAmount, Order order) => baseAmount;
    }

    public sealed class PriceEngineService
    {
        private readonly IEnumerable<ITaxStrategy> _strategies;
        private readonly MidpointRounding _rounding;

        public PriceEngineService(IEnumerable<ITaxStrategy> strategies, MidpointRounding rounding = MidpointRounding.AwayFromZero)
        {
            _strategies = strategies ?? throw new ArgumentNullException(nameof(strategies));
            _rounding = rounding;
        }

        public decimal Total(Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));
            if (order.Root is null) throw new ArgumentException("Order.Root is required", nameof(order));

            var subtotal = order.Root.GetSubtotal();

            var strategy = _strategies.FirstOrDefault(s => s.AppliesTo(order)) ?? new NoTaxStrategy();
            var total = strategy.Apply(subtotal, order);

            return Math.Round(total, 2, _rounding);
        }
    }


    internal static class Program
    {
        private static void Main()
        {
            var laptop = new Item("Laptop", 1000m, 1);
            var mouse  = new Item("Mouse",    50m, 2);  
            var kb     = new Item("Keyboard", 80m, 1);  


            var peripherals = new Bundle("Peripherals", 0.05m);
            peripherals.Add(mouse);
            peripherals.Add(kb);


            var backToSchool = new Bundle("BackToSchool", 0.10m);
            backToSchool.Add(laptop);
            backToSchool.Add(peripherals);


            var root = new Bundle("OrderRoot");
            root.Add(backToSchool);


            var strategies = new ITaxStrategy[]
            {
                new UsTaxStrategy(),
                new FrTaxStrategy(),
                new ExportTaxStrategy()
            };
			
            var engine = new PriceEngineService(strategies);


            Console.WriteLine(root.Print());
            Console.WriteLine();

            // Subtotal esperado: 1053.90
            Console.WriteLine($"Subtotal: {root.GetSubtotal():0.00}");

            // Totales esperados
            var orderUS = new Order("US", root);
            var orderFR = new Order("FR", root);
            var orderEX = new Order("EXPORT", root);

            Console.WriteLine($"Total (US 7%): {engine.Total(orderUS):0.00}");     // 1127.67
            Console.WriteLine($"Total (FR 20%): {engine.Total(orderFR):0.00}");    // 1264.68
            Console.WriteLine($"Total (Export 0%): {engine.Total(orderEX):0.00}"); // 1053.90
        }
    }
}
