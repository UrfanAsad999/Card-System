using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public class CardService : ICardService
    {
        public static List<Card> cards = new List<Card>();
        public void AddCard(Card card)
        {
            if (cards.Any(x => x.CardNumber == card.CardNumber))
            {
                Console.WriteLine("Bu artiq var");
                return;
            }
            cards.Add(card);
        }

        public Card GetCard(string cardNumber)
        {
            return cards.FirstOrDefault(c => c.CardNumber == cardNumber);
        }
    }
}
