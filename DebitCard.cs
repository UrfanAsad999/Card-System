using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public class DebitCard : Card
    {
        public DebitCard(string cardNumber, Bank bank, decimal balance)
      : base(cardNumber, bank, balance)
        {
        }

        public override bool WithDraw(decimal amount)
        {
            if (amount <= 0 || Balance < amount)
                return false;

            Balance -= amount;


            return true;
        }
    }
}
