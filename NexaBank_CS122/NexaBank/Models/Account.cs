using System;
using System.Collections.Generic;
using System.Linq;

namespace NexaBank.Models
{
    // ─────────────────────────────────────────────
    //  Abstract base class — demonstrates abstraction
    //  and encapsulation (OOP core concept)
    // ─────────────────────────────────────────────
    public abstract class Account
    {
        // ── Private backing fields (Encapsulation) ──
        private decimal _balance;
        private readonly List<Transaction> _transactions;

        // ── Properties ──
        public string AccountNumber { get; protected set; }
        public string FirstName     { get; private set; }
        public string LastName      { get; private set; }
        public string Pin           { get; private set; }
        public AccountStatus Status { get; private set; }
        public DateTime OpenedDate  { get; private set; }

        public string FullName => $"{FirstName} {LastName}";

        // Read-only balance — cannot be set externally
        public decimal Balance
        {
            get => _balance;
            private set => _balance = value;
        }

        // Abstract properties — subclasses must define these
        public abstract string AccountType { get; }
        public abstract decimal InterestRate { get; }   // Annual interest %
        public abstract decimal MinimumBalance { get; }

        // Expose transactions as read-only
        public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

        // ── Constructor ──
        protected Account(string firstName, string lastName, string pin, decimal initialDeposit)
        {
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("First name cannot be empty.");
            if (string.IsNullOrWhiteSpace(lastName))  throw new ArgumentException("Last name cannot be empty.");
            if (pin.Length != 4 || !pin.All(char.IsDigit)) throw new ArgumentException("PIN must be exactly 4 digits.");
            if (initialDeposit < MinimumBalance)
                throw new ArgumentException($"Minimum initial deposit for {AccountType} is {MinimumBalance:C}.");

            FirstName    = firstName;
            LastName     = lastName;
            Pin          = pin;
            AccountNumber = GenerateAccountNumber();
            Status        = AccountStatus.Active;
            OpenedDate    = DateTime.Now;
            _balance      = 0;
            _transactions = new List<Transaction>();

            // Record opening deposit
            ApplyDeposit(initialDeposit, "Initial deposit");
        }

        // ─────────────────────────────────────────────
        //  Core Operations
        // ─────────────────────────────────────────────
        public Transaction Deposit(decimal amount, string description = "Deposit")
        {
            ValidateActive();
            if (amount <= 0) throw new InvalidOperationException("Deposit amount must be greater than zero.");

            _balance += amount;
            var tx = new Transaction(TransactionType.Deposit, amount, description, _balance);
            _transactions.Add(tx);
            return tx;
        }

        public Transaction Withdraw(decimal amount, string description = "Withdrawal")
        {
            ValidateActive();
            if (amount <= 0)           throw new InvalidOperationException("Withdrawal amount must be greater than zero.");
            if (amount > _balance)     throw new InvalidOperationException($"Insufficient funds. Available balance: {_balance:C}");
            if (_balance - amount < 0) throw new InvalidOperationException("This withdrawal would exceed your available balance.");

            _balance -= amount;
            var tx = new Transaction(TransactionType.Withdrawal, amount, description, _balance);
            _transactions.Add(tx);
            return tx;
        }

        // Apply interest — called by Bank service monthly
        public void ApplyMonthlyInterest()
        {
            ValidateActive();
            decimal interest = Math.Round(_balance * (InterestRate / 100m / 12m), 2);
            if (interest > 0)
            {
                _balance += interest;
                _transactions.Add(new Transaction(
                    TransactionType.Deposit,
                    interest,
                    $"Monthly interest ({InterestRate}% p.a.)",
                    _balance));
            }
        }

        public bool VerifyPin(string pin) => Pin == pin;

        public void ChangePin(string oldPin, string newPin)
        {
            if (!VerifyPin(oldPin)) throw new InvalidOperationException("Incorrect current PIN.");
            if (newPin.Length != 4 || !newPin.All(char.IsDigit)) throw new ArgumentException("New PIN must be exactly 4 digits.");
            Pin = newPin;
        }

        public void CloseAccount(string pin)
        {
            if (!VerifyPin(pin)) throw new InvalidOperationException("Incorrect PIN.");
            if (_balance > 0) throw new InvalidOperationException($"Please withdraw your remaining balance of {_balance:C} before closing.");
            Status = AccountStatus.Closed;
        }

        // ─────────────────────────────────────────────
        //  Helpers
        // ─────────────────────────────────────────────

        // Internal — bypasses validation for constructor use
        private void ApplyDeposit(decimal amount, string description)
        {
            _balance += amount;
            _transactions.Add(new Transaction(TransactionType.Deposit, amount, description, _balance));
        }

        private void ValidateActive()
        {
            if (Status != AccountStatus.Active)
                throw new InvalidOperationException("This account is not active.");
        }

        private string GenerateAccountNumber()
        {
            return "NEX" + new Random().Next(1000000, 9999999).ToString();
        }

        public override string ToString()
        {
            return $"[{AccountNumber}] {FullName} — {AccountType} | Balance: {Balance:C} | Status: {Status}";
        }
    }

    public enum AccountStatus
    {
        Active,
        Closed,
        Frozen
    }
}
