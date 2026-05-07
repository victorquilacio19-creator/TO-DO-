using System;

namespace NexaBank.Models
{
    // Represents a single financial operation on an account
    public class Transaction
    {
        public string TransactionId { get; private set; }
        public TransactionType Type { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public DateTime Date { get; private set; }

        public Transaction(TransactionType type, decimal amount, string description, decimal balanceAfter)
        {
            TransactionId = "TXN" + DateTime.Now.Ticks.ToString().Substring(10);
            Type = type;
            Amount = amount;
            Description = description;
            BalanceAfter = balanceAfter;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            string sign = Type == TransactionType.Deposit ? "+" : "-";
            return $"[{Date:MM/dd/yyyy HH:mm}] {Type,-10} {sign}{Amount,12:C}  |  {Description,-30}  |  Balance: {BalanceAfter:C}";
        }
    }

    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer
    }
}
