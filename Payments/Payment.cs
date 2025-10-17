using System;
using System.Collections.Generic;

namespace ConsoleApp2.Payments
{
    public abstract class Payment
    {
        public decimal Amount { get; }
        public string Currency { get; }
        public DateTime CreatedUtc { get; }
        public DateTime? ProcessedUtc { get; protected set; }

        public event EventHandler<PaymentProcessedEventArgs>? Processed;

        protected Payment(decimal amount, string currency)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive");
            if (string.IsNullOrEmpty(currency)) throw new ArgumentException("Currency required");

            Amount = amount;
            Currency = currency;
            CreatedUtc = DateTime.UtcNow;
        }

        public void Process()
        {
            if (Amount <= 0) throw new InvalidOperationException("Invalid amount");
            if (string.IsNullOrEmpty(Currency)) throw new InvalidOperationException("Invalid currency");

            OnBeforeProcess();
            DoProcess();
            OnAfterProcess();
            OnProcessed(new PaymentProcessedEventArgs(this));
        }

        protected virtual void OnBeforeProcess() { }
        protected abstract void DoProcess();
        protected virtual void OnAfterProcess() => ProcessedUtc = DateTime.UtcNow;
        protected virtual void OnProcessed(PaymentProcessedEventArgs e) => Processed?.Invoke(this, e);
    }

    public class PaymentProcessedEventArgs : EventArgs
    {
        public Payment Payment { get; }
        public PaymentProcessedEventArgs(Payment payment) => Payment = payment;
    }
}