using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CheckoutDemo
{
    public interface ICheckoutService
    {
        Task<CheckoutResult> CheckoutAsync(
            string country,
            List<CartItem> items,
            string cardNumber,
            string email);
    }

    public class CheckoutFacade : ICheckoutService
    {
        private readonly IProductCatalog _catalog;
        private readonly IInventory _inventory;
        private readonly ITaxService _tax;
        private readonly IPaymentService _payment;
        private readonly INotifier _notifier;

        public CheckoutFacade(IProductCatalog c, IInventory i, ITaxService t, IPaymentService p, INotifier n)
           => (_catalog, _inventory, _tax, _payment, _notifier) = (c, i, t, p, n);

        public async Task<CheckoutResult> CheckoutAsync(
            string country,
            List<CartItem> items,
            string cardNumber,
            string email)
        {
            Console.WriteLine("Ejecutando checkout real...");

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

    public class CheckoutProxy : ICheckoutService
    {
        private readonly ICheckoutService _realCheckout;
        private bool _alreadyExecuted = false;

        public CheckoutProxy(ICheckoutService realCheckout)
        {
            _realCheckout = realCheckout;
        }

        public async Task<CheckoutResult> CheckoutAsync(
            string country,
            List<CartItem> items,
            string cardNumber,
            string email)
        {
            if (_alreadyExecuted)
            {
                Console.WriteLine("Checkout ya fue ejecutado. Bloqueado por proxy.");

                return new CheckoutResult
                {
                    Success = false,
                    Message = "Checkout ya ejecutado"
                };
            }

            Console.WriteLine("Proxy permite ejecución...");

            var result = await _realCheckout.CheckoutAsync(
                country, items, cardNumber, email);

            _alreadyExecuted = true;

            return result;
        }
    }

    public void Main()
    {
            var facade = new CheckoutFacade();
            var proxy = new CheckoutProxy(facade);

            // Primera llamada
            await proxy.CheckoutAsync("VE", items, "123", "test@test.com");

            // Segunda llamada (bloqueada)
            await proxy.CheckoutAsync("VE", items, "123", "test@test.com")
     }
}
