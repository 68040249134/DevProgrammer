using System;
using System.Globalization;
namespace ProductCalculatorWorkshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal DiscountRate = 0.10m;
            const decimal MinimumDiscount = 1000m;
            Console.Write("Product name: ");
            string? productName = Console.ReadLine();
            Console.Write("Unit price: ");
            string? priceText = Console.ReadLine();
            Console.Write("Quantity: ");
            string? quantityText = Console.ReadLine();
            bool validPrice = decimal.TryParse(
                priceText, out decimal unitPrice);
            bool validQuantity = int.TryParse(
                quantityText, out int quantity);
            if (string.IsNullOrWhiteSpace(productName) 
            || !validPrice || !validQuantity
            || unitPrice < 0 || quantity < 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            decimal total = unitPrice * quantity;
            decimal discount = 0m;
            if (total >= MinimumDiscount)
            {
                discount = total * DiscountRate;
            }
            Console.WriteLine($"Total: {total:C}");
            Console.WriteLine($"Discount: {discount:C}");
            decimal subtotal = total - discount;
            decimal vat = subtotal * VatRate;
            decimal netAmount = subtotal + vat;
            Console.WriteLine($"VAT: {vat}");
            Console.WriteLine($"Net amount: {netAmount:C}");
            Console.WriteLine();
            Console.WriteLine("=== Product Summary ===");
            Console.WriteLine($"Product name: {productName}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total: {total:N2}");
            Console.WriteLine($"Discount: {discount:N2}");
            Console.WriteLine($"VAT: {vat:N2}");
            Console.WriteLine($"Net amount: {netAmount:N2}");
            // TODO 1-3: Input
            // TODO 4: Validation
            // TODO 5a: Total and discount
            // TODO 5b: VAT and net amount
            // TODO 6: Output
        }
    }
}
