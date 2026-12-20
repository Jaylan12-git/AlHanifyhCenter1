using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ValueObjects
{
    public readonly record struct Money
    {
        public decimal Amount { get; }
        public string Currency { get; }
        private Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }
        public static Money Create(decimal amount, string currency)
        {
            if (amount <= 0)
            {

                throw new ArgumentException("لا يمكن اضافة قيمة سالبة او صفر");

            }
            if (string.IsNullOrWhiteSpace(currency.Trim().ToUpperInvariant()))
            {
                throw new ArgumentException("لم يتم تحديد العملة");
            }
            return new Money(amount, currency);

        }
    }
}
