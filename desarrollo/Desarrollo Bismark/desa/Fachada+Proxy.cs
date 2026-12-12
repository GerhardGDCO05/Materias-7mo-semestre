using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CheckoutDemo
{
    public record CartItem(string ProductId, int Qty);
    public record Product(string Id, string Name, decimal UnitPrice);
    public record CheckoutRequest(string Country, string UserId, IEnumerable<CartItem> Items, string CardToken, string Email);
    public record CheckoutResult(string TransactionId, decimal Subtotal, decimal TaxRate, decimal Total);

    public interface IProductCatalog { Task<Product?> GetByIdAsync(string productId, CancellationToken ct); }
    public interface IInventory     { Task<bool>     ReserveAsync(string productId, int qty, CancellationToken ct); }
    public interface ITaxService    { Task<decimal>  GetRateAsync(string country, CancellationToken ct); } // ej: FR -> 0.20
    public interface IPaymentService{ Task<string>   ChargeAsync(decimal amount, string cardToken, CancellationToken ct); }
    public interface INotifier      { Task           SendAsync(string email, string subject, string body, CancellationToken ct); }
    public interface ICurrentUser   { bool HasPermission(string permission); }

    public interface ICheckoutFacade
    {
        Task<CheckoutResult> CheckoutAsync(CheckoutRequest request, CancellationToken ct);
    }

    public sealed class CheckoutFacade : ICheckoutFacade
    {
        private readonly IProductCatalog _catalog;
        private readonly IInventory _inventory;
        private readonly ITaxService _tax;
        private readonly IPaymentService _payment;
        private readonly INotifier _notifier;

        public CheckoutFacade(IProductCatalog c, IInventory i, ITaxService t, IPaymentService p, INotifier n)
            => (_catalog, _inventory, _tax, _payment, _notifier) = (c, i, t, p, n);

        public async Task<CheckoutResult> CheckoutAsync(CheckoutRequest req, CancellationToken ct)
        {
            // 1) Subtotal + reserva de inventario
            decimal subtotal = 0m;
            foreach (var item in req.Items)
            {
                var p = await _catalog.GetByIdAsync(item.ProductId, ct)
                        ?? throw new InvalidOperationException($"Producto {item.ProductId} no existe.");
                if (item.Qty <= 0) throw new InvalidOperationException($"Cantidad inválida para {item.ProductId}.");

                var ok = await _inventory.ReserveAsync(item.ProductId, item.Qty, ct);
                if (!ok) throw new InvalidOperationException($"Sin stock para {item.ProductId}.");

                subtotal += p.UnitPrice * item.Qty;
            }


            var rate = await _tax.GetRateAsync(req.Country, ct);
            var total = Math.Round(subtotal * (1 + rate), 2, MidpointRounding.AwayFromZero);


            var txId = await _payment.ChargeAsync(total, req.CardToken, ct);


            try
            {
                await _notifier.SendAsync(req.Email, "Compra confirmada", $"TX: {txId} | Total: {total:0.00}", ct);
            }
            catch
            {
                // En una app real: loggear. No revertimos compra para mantener el foco del ejercicio.
            }

            return new CheckoutResult(txId, subtotal, rate, total);
        }
    }


    public sealed class CachingTaxServiceProxy : ITaxService
    {
        private readonly ITaxService _inner;
        private readonly Dictionary<string, (decimal rate, DateTimeOffset exp)> _cache = new();
        private readonly TimeSpan _ttl = TimeSpan.FromMinutes(5);

        public int RealCalls { get; private set; }  // para diagnóstico / demo

        public CachingTaxServiceProxy(ITaxService inner) => _inner = inner;

        public async Task<decimal> GetRateAsync(string country, CancellationToken ct)
        {
            var key = (country ?? "").ToUpperInvariant();
            if (_cache.TryGetValue(key, out var hit) && hit.exp > DateTimeOffset.UtcNow)
                return hit.rate;

            var rate = await _inner.GetRateAsync(country, ct);
            RealCalls++;
            _cache[key] = (rate, DateTimeOffset.UtcNow.Add(_ttl));
            return rate;
        }
    }


    public sealed class PaymentProtectionProxy : IPaymentService
    {
        private readonly IPaymentService _inner;
        private readonly ICurrentUser _current;

        public PaymentProtectionProxy(IPaymentService inner, ICurrentUser current)
            => (_inner, _current) = (inner, current);

        public Task<string> ChargeAsync(decimal amount, string cardToken, CancellationToken ct)
        {
            if (!_current.HasPermission("PAYMENT_EXECUTE"))
                throw new UnauthorizedAccessException("Missing permission PAYMENT_EXECUTE");
            return _inner.ChargeAsync(amount, cardToken, ct);
        }
    }


    public sealed class InMemoryCatalog : IProductCatalog
    {
        private readonly Dictionary<string, Product> _db = new()
        {
            ["P1"] = new("P1", "Laptop", 1000m),
            ["P2"] = new("P2", "Mouse",    50m),
        };

        public Task<Product?> GetByIdAsync(string productId, CancellationToken ct)
            => Task.FromResult(_db.TryGetValue(productId, out var p) ? p : null);
    }

    public sealed class InMemoryInventory : IInventory
    {
        private readonly Dictionary<string, int> _stock = new()
        {
            ["P1"] = 10,
            ["P2"] = 50,
        };

        public Task<bool> ReserveAsync(string productId, int qty, CancellationToken ct)
        {
            if (!_stock.TryGetValue(productId, out var s) || qty <= 0 || s < qty) return Task.FromResult(false);
            _stock[productId] = s - qty;
            return Task.FromResult(true);
        }
    }

    public sealed class FakeTaxService : ITaxService
    {
        public Task<decimal> GetRateAsync(string country, CancellationToken ct)
        {
            var code = (country ?? "").ToUpperInvariant();
            return Task.FromResult(code switch
            {
                "FR" => 0.20m,
                "US" => 0.07m,
                _    => 0.00m
            });
        }
    }

    public sealed class FakePaymentService : IPaymentService
    {
        public Task<string> ChargeAsync(decimal amount, string cardToken, CancellationToken ct)
            => Task.FromResult("TX-123");
    }

    public sealed class ConsoleNotifier : INotifier
    {
        public Task SendAsync(string email, string subject, string body, CancellationToken ct)
        {
            Console.WriteLine($"[EMAIL to:{email}] {subject} | {body}");
            return Task.CompletedTask;
        }
    }

    public sealed class SimpleCurrentUser : ICurrentUser
    {
        private readonly bool _canPay;
        public SimpleCurrentUser(bool canPay) => _canPay = canPay;
        public bool HasPermission(string permission) => permission == "PAYMENT_EXECUTE" && _canPay;
    }

    public class Program
    {
        public static async Task Main()
        {
            var ct = CancellationToken.None;


            var catalog = new InMemoryCatalog();
            var notifier = new ConsoleNotifier();

            var taxReal  = new FakeTaxService();
            var taxProxy = new CachingTaxServiceProxy(taxReal);


            Console.WriteLine("=== Escenario 1: FR con permiso ===");
            var inv1 = new InMemoryInventory();
            var userAllowed = new SimpleCurrentUser(canPay: true);
            var payment1 = new PaymentProtectionProxy(new FakePaymentService(), userAllowed);
            var facade1 = new CheckoutFacade(catalog, inv1, taxProxy, payment1, notifier);

            var req = new CheckoutRequest(
                Country: "FR",
                UserId: "u-001",
                Items: new[]
                {
                    new CartItem("P1", 1),   // Laptop $1000
                    new CartItem("P2", 2)    // Mouse  $100
                },
                CardToken: "tok_visa",
                Email: "customer@example.com"
            );

            var result1 = await facade1.CheckoutAsync(req, ct);
            Console.WriteLine($"Subtotal: {result1.Subtotal:0.00} (esperado 1100.00)");
            Console.WriteLine($"TaxRate:  {result1.TaxRate:P0} (esperado 20%)");
            Console.WriteLine($"Total:    {result1.Total:0.00} (esperado 1320.00)");
            Console.WriteLine($"TxId:     {result1.TransactionId}");
            Console.WriteLine($"TaxService.RealCalls = {taxProxy.RealCalls} (esperado 1)");
            Console.WriteLine();


            Console.WriteLine("=== Escenario 1b: FR con permiso (segunda compra, caché) ===");
            var inv1b = new InMemoryInventory(); // inventario nuevo para el segundo intento
            var payment1b = new PaymentProtectionProxy(new FakePaymentService(), userAllowed);
            var facade1b = new CheckoutFacade(catalog, inv1b, taxProxy, payment1b, notifier);

            var result1b = await facade1b.CheckoutAsync(req, ct);
            Console.WriteLine($"Subtotal: {result1b.Subtotal:0.00} (esperado 1100.00)");
            Console.WriteLine($"TaxRate:  {result1b.TaxRate:P0} (esperado 20%)");
            Console.WriteLine($"Total:    {result1b.Total:0.00} (esperado 1320.00)");
            Console.WriteLine($"TaxService.RealCalls = {taxProxy.RealCalls} (esperado 1, uso de caché)");
            Console.WriteLine();

            Console.WriteLine("=== Escenario 2: FR SIN permiso (debe fallar antes de cobrar) ===");
            var inv2 = new InMemoryInventory();
            var userDenied = new SimpleCurrentUser(canPay: false);
            var payment2 = new PaymentProtectionProxy(new FakePaymentService(), userDenied);
            var facade2 = new CheckoutFacade(catalog, inv2, taxProxy, payment2, notifier);

            try
            {
                _ = await facade2.CheckoutAsync(req, ct);
                Console.WriteLine("ERROR: se esperaba UnauthorizedAccessException y no ocurrió.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"OK: Bloqueado por proxy de protección -> {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Fin de la demo ===");
        }
    }
}
