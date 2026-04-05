using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public static class CardExtensions
    {
        public static string MaskCardNumber(this Card card)
        {
            return $"{card.CardNumber.Substring(0, 4)} **** **** {card.CardNumber.Substring(12)}";
        }

        public static bool ExpenseWithBonus(this Card card, decimal amount)
        {
            if (amount <= 0 || card.Balance < amount)
                return false;

            card.Balance -= amount;

            decimal bonusPercent = card.Bank switch
            {
                Bank.ABB => 0.02m,
                Bank.Leo => 0.04m,
                Bank.Kapital => 0.05m,
                _ => 0
            };

            card.Bonus += amount * bonusPercent;

            return true;
        }
    }


}
