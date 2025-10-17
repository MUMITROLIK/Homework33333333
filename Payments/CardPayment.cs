using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Payments
{
    public class CardPayment : Payment, IRefundable
    {
        public string CardMasked { get; }
        public string? AuthCode { get; private set; }

        public CardPayment(decimal amount, string currency, string cardMasked)
            : base(amount, currency) => CardMasked = cardMasked;

        protected override void DoProcess()
        {
            AuthCode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Console.WriteLine($"Card payment: {Amount} {Currency}, Card: {CardMasked}, Auth: {AuthCode}");
        }

        public void Refund(decimal amount)
        {
            if (amount <= 0 || amount > Amount) throw new ArgumentException("Invalid refund amount");
            Console.WriteLine($"Refunded {amount} {Currency} from card {CardMasked}");
        }
    }
}