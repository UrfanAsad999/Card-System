using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public interface ICardService
    {
        public Card GetCard(string id);
        public void AddCard(Card card);
    }
}
