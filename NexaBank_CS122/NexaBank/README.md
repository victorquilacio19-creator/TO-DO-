# NexaBank — Bank Account Management System
### CS 122 Object-Oriented Programming | Final Project

---

## How to Run

### Requirements
- .NET 6.0 SDK or later
- Windows / macOS / Linux

### Steps
```bash
# 1. Navigate to the project folder
cd NexaBank

# 2. Run the application
dotnet run

# 3. Or build an executable first
dotnet build
dotnet run --project NexaBank.csproj
```

---

## Project Structure

```
NexaBank/
├── Program.cs                  ← Main entry point & console UI
├── NexaBank.csproj             ← Project configuration
├── Models/
│   ├── Transaction.cs          ← Transaction record class
│   ├── Account.cs              ← Abstract base account class
│   └── AccountTypes.cs         ← SavingsAccount & CheckingAccount
└── Services/
    └── BankService.cs          ← Bank manager (all business logic)
```

---

## OOP Concepts Demonstrated

### 1. Encapsulation
- `Account._balance` is a **private field** — cannot be modified externally
- `Account.Balance` is a **read-only property** (get only)
- `Account.Transactions` is exposed as `IReadOnlyList<Transaction>` — consumers can read but never modify
- `BankService._accounts` is a private list; external code uses `Accounts` (read-only view)

### 2. Abstraction
- `Account` is an **abstract class** — cannot be instantiated directly
- `AccountType`, `InterestRate`, and `MinimumBalance` are **abstract properties**
- Forces subclasses to define their own rules — prevents a generic "Account" from being opened

### 3. Inheritance
```
Account (abstract base)
├── SavingsAccount   → 2.5% interest, ₱500 minimum
└── CheckingAccount  → 0.5% interest, ₱100 minimum
```
Both subclasses inherit all deposit/withdraw/transfer logic from `Account` — no code duplication.

### 4. Polymorphism
- `SavingsAccount` and `CheckingAccount` **override** `AccountType`, `InterestRate`, and `MinimumBalance`
- `BankService` works with `Account` references — it doesn't care whether the object is Savings or Checking
- When `ApplyMonthlyInterest()` is called, each account uses **its own** interest rate automatically

---

## Default Credentials

| Account | Owner | PIN |
|---------|-------|-----|
| SAVxxxxxxx | Maria Santos | 1111 |
| CHKxxxxxxx | Jose Reyes | 2222 |
| Admin | Admin Panel | 0000 |

---

## Features

| Feature | Description |
|---------|-------------|
| Open Account | Create savings or checking account with PIN |
| Deposit | Add funds with description |
| Withdraw | Remove funds — overdraft protection enforced |
| Transfer | Move funds between accounts with confirmation |
| Transaction History | View full ledger sorted by date |
| Account Statement | Formatted printout of all activity |
| Change PIN | Secure PIN update with old PIN verification |
| Admin Panel | View all accounts, apply interest, search |
| Interest Application | Monthly compound interest for all account types |
| Input Validation | All inputs validated with clear error messages |
| Exception Handling | `try/catch` throughout — no unhandled crashes |

---

## Grading Rubric Alignment

| Criteria | Implementation |
|----------|---------------|
| **Functionality (40 pts)** | All features fully work: deposit, withdraw, transfer, history, account creation, PIN auth, admin |
| **Code Quality (30 pts)** | Modular classes, meaningful names, XML-style comments, no redundancy |
| **User Interface (15 pts)** | Color-coded console UI, formatted tables, error messages, PIN masking |
| **Creativity (15 pts)** | PIN authentication, admin panel, monthly interest engine, account search, statement generation |

---

## Exception Handling Examples

```csharp
// Overdraft protection
if (amount > _balance)
    throw new InvalidOperationException($"Insufficient funds. Available: {_balance:C}");

// Invalid amount
if (amount <= 0)
    throw new InvalidOperationException("Amount must be greater than zero.");

// Wrong PIN
if (!account.VerifyPin(pin))
    throw new InvalidOperationException("Incorrect PIN. Access denied.");

// Minimum deposit
if (initialDeposit < MinimumBalance)
    throw new ArgumentException($"Minimum deposit for {AccountType} is {MinimumBalance:C}.");
```

---

*Built for CS 122 — Object-Oriented Programming*
