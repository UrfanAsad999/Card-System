using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kard_Sistemi
{
    public interface ITransactionService
    {
        List<Transaction> GetAll();
        void AddTransaction(Transaction transaction);
        List<Transaction> GetByCardNumber(string cardNumber);
        List<Transaction> GetByDateRange(DateTime start, DateTime end);
    }
}
