using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Payments
{
    public class CryptoPayment : Payment
    {
        public string? TxHash { get; private set; }

        public CryptoPayment(decimal amount, string currency) : base(amount, currency) { }

        protected override void DoProcess()
        {
            TxHash = "0x" + Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16);
            Console.WriteLine($"Crypto payment: {Amount} {Currency}, Hash: {TxHash}");
        }
    }
}
