#define DEBUG_ACCOUNT  // Символ условной компиляции

using System;
namespace tumakov14
{
    public class BankTransaction
    {
        public DateTime DateTime{ get; }
        public decimal Amount{ get; }
        public string Description { get; }

        public BankTransaction(decimal amount, string description)
        {
            Amount = amount;
            DateTime = DateTime.Now;
            Description = description;
        }

        public override string ToString()
        {
            return $"{DateTime:dd.MM.yyyy HH:mm} | {Amount} | {Description}";
        }
    }
}
