using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public class Transaction
    {
        private static int _idCounter = 1;

        public int Id { get; set; }
        public string CardNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public Transaction(string cardNumber, decimal amount)
        {
            Id = _idCounter++;
            CardNumber = cardNumber;
            Amount = amount;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Id} | {CardNumber} | {Amount} | {Date}";
        }
    }
}
