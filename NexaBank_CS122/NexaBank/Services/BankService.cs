using System;
using System.Collections.Generic;
using System.Linq;
using NexaBank.Models;

namespace NexaBank.Services
{
    // ─────────────────────────────────────────────
    //  BankService — central manager for all accounts
    //  Demonstrates encapsulation of business logic
    // ─────────────────────────────────────────────
    public class BankService
    {
        private readonly List<Account> _accounts = new List<Account>();

        public string BankName { get; }

        public BankService(string bankName)
        {
            BankName = bankName;
        }

        // ── Read-only view of all accounts ──
        public IReadOnlyList<Account> Accounts => _accounts.AsReadOnly();

        // ── Computed properties ──
        public decimal TotalDeposits  => _accounts.Sum(a => a.Balance);
        public int     ActiveAccounts => _accounts.Count(a => a.Status == AccountStatus.Active);

        public IEnumerable<Transaction> AllTransactions =>
            _accounts
                .SelectMany(a => a.Transactions.Select(t => t))
                .OrderByDescending(t => t.Date);

        // ─────────────────────────────────────────────
        //  Account Creation
        // ─────────────────────────────────────────────
        public Account OpenAccount(string firstName, string lastName, string pin,
                                   string accountType, decimal initialDeposit)
        {
            Account account = accountType.ToLower() switch
            {
                "savings"  => new SavingsAccount(firstName, lastName, pin, initialDeposit),
                "checking" => new CheckingAccount(firstName, lastName, pin, initialDeposit),
                _ => throw new ArgumentException("Invalid account type. Use 'savings' or 'checking'.")
            };

            _accounts.Add(account);
            return account;
        }

        // ─────────────────────────────────────────────
        //  Account Lookup
        // ─────────────────────────────────────────────
        public Account FindAccount(string accountNumber)
        {
            var account = _accounts.FirstOrDefault(
                a => a.AccountNumber.Equals(accountNumber, StringComparison.OrdinalIgnoreCase));

            if (account == null)
                throw new InvalidOperationException($"Account '{accountNumber}' not found.");

            return account;
        }

        public List<Account> SearchAccounts(string query)
        {
            query = query.ToLower();
            return _accounts
                .Where(a => a.FullName.ToLower().Contains(query) ||
                            a.AccountNumber.ToLower().Contains(query))
                .ToList();
        }

        // ─────────────────────────────────────────────
        //  Financial Operations
        // ─────────────────────────────────────────────
        public Transaction Deposit(string accountNumber, decimal amount, string description = "Deposit")
        {
            var account = FindAccount(accountNumber);
            return account.Deposit(amount, description);
        }

        public Transaction Withdraw(string accountNumber, decimal amount, string description = "Withdrawal")
        {
            var account = FindAccount(accountNumber);
            return account.Withdraw(amount, description);
        }

        public void Transfer(string fromAccountNumber, string toAccountNumber, decimal amount)
        {
            if (fromAccountNumber == toAccountNumber)
                throw new InvalidOperationException("Cannot transfer to the same account.");

            var from = FindAccount(fromAccountNumber);
            var to   = FindAccount(toAccountNumber);

            from.Withdraw(amount, $"Transfer to {toAccountNumber}");
            to.Deposit(amount, $"Transfer from {fromAccountNumber}");
        }

        // Apply interest to all active savings accounts
        public void ApplyMonthlyInterest()
        {
            foreach (var account in _accounts.Where(a => a.Status == AccountStatus.Active))
                account.ApplyMonthlyInterest();
        }

        // ─────────────────────────────────────────────
        //  Reporting
        // ─────────────────────────────────────────────
        public string GenerateSummaryReport()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════");
            sb.AppendLine($"  {BankName} — Account Summary Report");
            sb.AppendLine($"  Generated: {DateTime.Now:MMMM dd, yyyy  HH:mm}");
            sb.AppendLine("═══════════════════════════════════════════════════════════");
            sb.AppendLine($"  Total Accounts  : {_accounts.Count}");
            sb.AppendLine($"  Active Accounts : {ActiveAccounts}");
            sb.AppendLine($"  Total on Deposit: {TotalDeposits:C}");
            sb.AppendLine("───────────────────────────────────────────────────────────");

            foreach (var acct in _accounts)
            {
                sb.AppendLine($"  {acct.AccountNumber}  {acct.FullName,-25} {acct.AccountType,-10}  {acct.Balance,12:C}  [{acct.Status}]");
            }

            sb.AppendLine("═══════════════════════════════════════════════════════════");
            return sb.ToString();
        }

        public string GenerateAccountStatement(string accountNumber)
        {
            var acct = FindAccount(accountNumber);
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("═══════════════════════════════════════════════════════════");
            sb.AppendLine($"  {BankName} — Account Statement");
            sb.AppendLine($"  Account  : {acct.AccountNumber}");
            sb.AppendLine($"  Name     : {acct.FullName}");
            sb.AppendLine($"  Type     : {acct.AccountType}");
            sb.AppendLine($"  Opened   : {acct.OpenedDate:MMMM dd, yyyy}");
            sb.AppendLine($"  Interest : {acct.InterestRate}% p.a.");
            sb.AppendLine($"  Status   : {acct.Status}");
            sb.AppendLine($"  Balance  : {acct.Balance:C}");
            sb.AppendLine("───────────────────────────────────────────────────────────");
            sb.AppendLine("  TRANSACTION HISTORY");
            sb.AppendLine("───────────────────────────────────────────────────────────");

            foreach (var tx in acct.Transactions.OrderByDescending(t => t.Date))
                sb.AppendLine("  " + tx.ToString());

            sb.AppendLine("═══════════════════════════════════════════════════════════");
            return sb.ToString();
        }
    }
}
