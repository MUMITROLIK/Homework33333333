using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Payments
{
    public class CashPayment : Payment
    {
        public CashPayment(decimal amount, string currency) : base(amount, currency) { }

        protected override void DoProcess() => Console.WriteLine($"Cash payment: {Amount} {Currency}");
    }
}