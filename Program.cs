
using System;
using System.Collections.Generic;
using System.Linq;
using ConsoleApp2.Payments;

namespace ConsoleApp2
{
    class Program
    {
        static void Main()
        {
            var payments = new Payment[]
            {
            new CashPayment(100, "USD"),
            new CardPayment(200, "USD", "****1234"),
            new CryptoPayment(150, "USD")
            };

            ProcessPayments(payments);
            Console.WriteLine();

            var refundables = payments.OfType<IRefundable>();
            ProcessRefunds(refundables, 50);

            Console.WriteLine("\nПрограмма завершена. Нажмите Enter для выхода...");
            Console.ReadLine();
        }

        static void ProcessPayments(IEnumerable<Payment> payments)
        {
            foreach (var payment in payments)
            {
                payment.Processed += (sender, e) =>
                    Console.WriteLine($"Processed: {e.Payment.GetType().Name}");

                payment.Process();
                Console.WriteLine($"Processed at: {payment.ProcessedUtc}");
                Console.WriteLine();
            }
        }

        static void ProcessRefunds(IEnumerable<IRefundable> refundables, decimal amount)
        {
            foreach (var refundable in refundables)
            {
                refundable.Refund(amount);
            }
        }
    
    }
  
}
