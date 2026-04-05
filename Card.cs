using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public enum Bank
    {
        ABB,
        Kapital,
        Leo
    }

    public abstract class Card
    {
        private int count = 1;

        public int Id { get; set; }

        public decimal Balance { get; set; }

        public decimal Bonus { get; set; }

        public string CardNumber { get; set; }

        public Bank Bank { get; set; }

        public Card(decimal balance, Bank bank, string cardnumber)
        {
            Balance = balance;
            Bank = bank;
            CardNumber = cardnumber;
            if (cardnumber.Length!=16 || !cardnumber.All(char.IsDigit))
            {
                throw new Exception("Nomre 16 reqemden ibaret olmalidir");
            }
        }

        protected Card(string cardNumber, Bank bank, decimal balance)
        {
            CardNumber = cardNumber;
            Bank = bank;
            Balance = balance;
        }

        public abstract bool WithDraw(decimal amount);
    }
}
