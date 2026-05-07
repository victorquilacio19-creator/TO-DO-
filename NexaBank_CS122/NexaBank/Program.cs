using System;
using System.Linq;
using NexaBank.Models;
using NexaBank.Services;

namespace NexaBank
{
    // ─────────────────────────────────────────────
    //  Program.cs — Main Console Application Entry
    //  CS 122 Final Project: Bank Account Management
    //  NexaBank
    // ─────────────────────────────────────────────
    class Program
    {
        private static BankService _bank = new BankService("NexaBank");
        private static Account _currentAccount = null;

        // Admin PIN for manager-level actions
        private const string ADMIN_PIN = "0000";

        static void Main(string[] args)
        {
            Console.Title = "NexaBank — Account Management System";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SeedSampleData();

            ShowWelcomeScreen();

            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": OpenAccount();            break;
                    case "2": LoginToAccount();         break;
                    case "3": AdminPanel();             break;
                    case "4": running = false;          break;
                    default:  PrintError("Invalid option. Please try again."); break;
                }
            }

            PrintHeader("Thank you for banking with NexaBank!");
            Console.WriteLine("\n  Goodbye.\n");
        }

        // ─────────────────────────────────────────────
        //  SCREENS
        // ─────────────────────────────────────────────

        static void ShowWelcomeScreen()
        {
            Console.Clear();
            SetColor(ConsoleColor.DarkYellow);
            Console.WriteLine(@"
  ███╗   ██╗███████╗██╗  ██╗ █████╗ ██████╗  █████╗ ███╗   ██╗██╗  ██╗
  ████╗  ██║██╔════╝╚██╗██╔╝██╔══██╗██╔══██╗██╔══██╗████╗  ██║██║ ██╔╝
  ██╔██╗ ██║█████╗   ╚███╔╝ ███████║██████╔╝███████║██╔██╗ ██║█████╔╝
  ██║╚██╗██║██╔══╝   ██╔██╗ ██╔══██║██╔══██╗██╔══██║██║╚██╗██║██╔═██╗
  ██║ ╚████║███████╗██╔╝ ██╗██║  ██║██████╔╝██║  ██║██║ ╚████║██║  ██╗
  ╚═╝  ╚═══╝╚══════╝╚═╝  ╚═╝╚═╝  ╚═╝╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═══╝╚═╝  ╚═╝
            ");
            ResetColor();
            PrintLine();
            Console.WriteLine("  Bank Account Management System  |  CS 122 Final Project");
            PrintLine();
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey(true);
        }

        static void ShowMainMenu()
        {
            Console.Clear();
            PrintHeader("NEXABANK — MAIN MENU");
            Console.WriteLine("  [1]  Open a New Account");
            Console.WriteLine("  [2]  Log In to My Account");
            Console.WriteLine("  [3]  Admin Panel");
            Console.WriteLine("  [4]  Exit");
            PrintLine();
            Console.Write("  Select an option: ");
        }

        static void ShowAccountMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader($"ACCOUNT — {_currentAccount.FullName}");
                SetColor(ConsoleColor.DarkYellow);
                Console.WriteLine($"  {_currentAccount.AccountType} Account  |  {_currentAccount.AccountNumber}");
                Console.WriteLine($"  Balance: {_currentAccount.Balance:C}");
                ResetColor();
                PrintLine();
                Console.WriteLine("  [1]  Deposit");
                Console.WriteLine("  [2]  Withdraw");
                Console.WriteLine("  [3]  Transfer Funds");
                Console.WriteLine("  [4]  View Transaction History");
                Console.WriteLine("  [5]  View Account Statement");
                Console.WriteLine("  [6]  Account Information");
                Console.WriteLine("  [7]  Change PIN");
                Console.WriteLine("  [8]  Log Out");
                PrintLine();
                Console.Write("  Select an option: ");

                string choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1": DoDeposit();             break;
                    case "2": DoWithdraw();            break;
                    case "3": DoTransfer();            break;
                    case "4": ViewTransactionHistory();break;
                    case "5": ViewStatement();         break;
                    case "6": ViewAccountInfo();       break;
                    case "7": ChangePin();             break;
                    case "8": _currentAccount = null; return;
                    default:  PrintError("Invalid option.");  break;
                }
            }
        }

        // ─────────────────────────────────────────────
        //  ACCOUNT OPERATIONS
        // ─────────────────────────────────────────────

        static void OpenAccount()
        {
            Console.Clear();
            PrintHeader("OPEN A NEW ACCOUNT");

            try
            {
                string firstName = Prompt("  First Name       : ");
                string lastName  = Prompt("  Last Name        : ");

                Console.WriteLine("  Account Type:");
                Console.WriteLine("    [1] Savings   (2.5% p.a. | Min. ₱500)");
                Console.WriteLine("    [2] Checking  (0.5% p.a. | Min. ₱100)");
                Console.Write("  Choose type      : ");
                string typeChoice = Console.ReadLine()?.Trim();
                string accountType = typeChoice == "1" ? "savings" :
                                     typeChoice == "2" ? "checking" :
                                     throw new ArgumentException("Invalid account type selection.");

                decimal deposit = PromptDecimal("  Initial Deposit  : ₱");
                string  pin     = PromptPin("  Set your PIN    : ");
                string  pinConf = PromptPin("  Confirm PIN     : ");

                if (pin != pinConf) throw new ArgumentException("PINs do not match.");

                var account = _bank.OpenAccount(firstName, lastName, pin, accountType, deposit);

                PrintLine();
                PrintSuccess("Account successfully opened!");
                Console.WriteLine($"\n  Account Number : {account.AccountNumber}");
                Console.WriteLine($"  Account Type   : {account.AccountType}");
                Console.WriteLine($"  Balance        : {account.Balance:C}");
                Console.WriteLine($"  Interest Rate  : {account.InterestRate}% p.a.");
                Console.WriteLine("\n  Please remember your Account Number and PIN.");
                Pause();
            }
            catch (Exception ex)
            {
                PrintError(ex.Message);
                Pause();
            }
        }

        static void LoginToAccount()
        {
            Console.Clear();
            PrintHeader("LOG IN TO YOUR ACCOUNT");

            try
            {
                string accountNumber = Prompt("  Account Number : ");
                string pin           = PromptPin("  PIN            : ");

                var account = _bank.FindAccount(accountNumber);

                if (!account.VerifyPin(pin))
                    throw new InvalidOperationException("Incorrect PIN. Access denied.");

                if (account.Status != AccountStatus.Active)
                    throw new InvalidOperationException($"This account is {account.Status}. Please contact the bank.");

                _currentAccount = account;
                PrintSuccess($"Welcome back, {account.FirstName}!");
                System.Threading.Thread.Sleep(800);
                ShowAccountMenu();
            }
            catch (Exception ex)
            {
                PrintError(ex.Message);
                Pause();
            }
        }

        static void DoDeposit()
        {
            Console.Clear();
            PrintHeader("DEPOSIT FUNDS");
            PrintBalance();

            try
            {
                decimal amount = PromptDecimal("  Amount to deposit : ₱");
                string  desc   = Prompt("  Description       : ");

                var tx = _currentAccount.Deposit(amount, string.IsNullOrWhiteSpace(desc) ? "Deposit" : desc);
                PrintLine();
                PrintSuccess($"₱{amount:N2} deposited successfully!");
                Console.WriteLine($"  New Balance : {_currentAccount.Balance:C}");
                Console.WriteLine($"  Txn ID      : {tx.TransactionId}");
                Pause();
            }
            catch (Exception ex) { PrintError(ex.Message); Pause(); }
        }

        static void DoWithdraw()
        {
            Console.Clear();
            PrintHeader("WITHDRAW FUNDS");
            PrintBalance();

            try
            {
                decimal amount = PromptDecimal("  Amount to withdraw : ₱");
                string  desc   = Prompt("  Description        : ");

                var tx = _currentAccount.Withdraw(amount, string.IsNullOrWhiteSpace(desc) ? "Withdrawal" : desc);
                PrintLine();
                PrintSuccess($"₱{amount:N2} withdrawn successfully!");
                Console.WriteLine($"  New Balance : {_currentAccount.Balance:C}");
                Console.WriteLine($"  Txn ID      : {tx.TransactionId}");
                Pause();
            }
            catch (Exception ex) { PrintError(ex.Message); Pause(); }
        }

        static void DoTransfer()
        {
            Console.Clear();
            PrintHeader("TRANSFER FUNDS");
            PrintBalance();

            try
            {
                string toAccount = Prompt("  Destination Account No. : ");
                decimal amount   = PromptDecimal("  Amount to transfer      : ₱");

                // Preview destination
                var dest = _bank.FindAccount(toAccount);
                Console.WriteLine($"\n  Sending to: {dest.FullName} ({dest.AccountNumber})");
                Console.Write("  Confirm transfer? [Y/N]: ");
                if (Console.ReadLine()?.Trim().ToUpper() != "Y") { Console.WriteLine("  Transfer cancelled."); Pause(); return; }

                _bank.Transfer(_currentAccount.AccountNumber, toAccount, amount);
                PrintLine();
                PrintSuccess($"₱{amount:N2} transferred to {dest.FullName}!");
                Console.WriteLine($"  New Balance : {_currentAccount.Balance:C}");
                Pause();
            }
            catch (Exception ex) { PrintError(ex.Message); Pause(); }
        }

        static void ViewTransactionHistory()
        {
            Console.Clear();
            PrintHeader($"TRANSACTION HISTORY — {_currentAccount.AccountNumber}");

            var txs = _currentAccount.Transactions.OrderByDescending(t => t.Date).ToList();

            if (!txs.Any())
            {
                Console.WriteLine("  No transactions yet.");
                Pause();
                return;
            }

            Console.WriteLine($"  {"DATE",-20} {"TYPE",-12} {"AMOUNT",12}  {"DESCRIPTION",-28}  {"BALANCE",12}");
            PrintLine();

            foreach (var tx in txs)
            {
                string sign = tx.Type == TransactionType.Deposit ? "+" : "-";
                ConsoleColor color = tx.Type == TransactionType.Deposit ? ConsoleColor.Green : ConsoleColor.Red;

                Console.Write($"  {tx.Date:MM/dd/yyyy HH:mm,-20} {tx.Type,-12} ");
                SetColor(color);
                Console.Write($"{sign}{tx.Amount,12:N2}");
                ResetColor();
                Console.WriteLine($"  {tx.Description,-28}  {tx.BalanceAfter,12:N2}");
            }

            PrintLine();
            Console.WriteLine($"  Total transactions: {txs.Count}");
            Pause();
        }

        static void ViewStatement()
        {
            Console.Clear();
            string statement = _bank.GenerateAccountStatement(_currentAccount.AccountNumber);
            Console.WriteLine(statement);
            Pause();
        }

        static void ViewAccountInfo()
        {
            Console.Clear();
            PrintHeader("ACCOUNT INFORMATION");
            Console.WriteLine($"  Account Number : {_currentAccount.AccountNumber}");
            Console.WriteLine($"  Full Name      : {_currentAccount.FullName}");
            Console.WriteLine($"  Account Type   : {_currentAccount.AccountType}");
            Console.WriteLine($"  Balance        : {_currentAccount.Balance:C}");
            Console.WriteLine($"  Interest Rate  : {_currentAccount.InterestRate}% per annum");
            Console.WriteLine($"  Min. Balance   : {_currentAccount.MinimumBalance:C}");
            Console.WriteLine($"  Opened         : {_currentAccount.OpenedDate:MMMM dd, yyyy}");
            Console.WriteLine($"  Status         : {_currentAccount.Status}");
            PrintLine();
            Pause();
        }

        static void ChangePin()
        {
            Console.Clear();
            PrintHeader("CHANGE PIN");

            try
            {
                string oldPin = PromptPin("  Current PIN : ");
                string newPin = PromptPin("  New PIN     : ");
                string confPin = PromptPin("  Confirm PIN : ");

                if (newPin != confPin) throw new ArgumentException("PINs do not match.");
                _currentAccount.ChangePin(oldPin, newPin);
                PrintSuccess("PIN changed successfully!");
                Pause();
            }
            catch (Exception ex) { PrintError(ex.Message); Pause(); }
        }

        // ─────────────────────────────────────────────
        //  ADMIN PANEL
        // ─────────────────────────────────────────────

        static void AdminPanel()
        {
            Console.Clear();
            PrintHeader("ADMIN PANEL");
            string pin = PromptPin("  Admin PIN : ");
            if (pin != ADMIN_PIN) { PrintError("Access denied. Incorrect admin PIN."); Pause(); return; }

            while (true)
            {
                Console.Clear();
                PrintHeader("ADMIN PANEL");
                Console.WriteLine("  [1]  View All Accounts");
                Console.WriteLine("  [2]  Generate Summary Report");
                Console.WriteLine("  [3]  Apply Monthly Interest (All Accounts)");
                Console.WriteLine("  [4]  Search Accounts");
                Console.WriteLine("  [5]  Back to Main Menu");
                PrintLine();
                Console.Write("  Select: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": AdminListAccounts();   break;
                    case "2": AdminSummaryReport();  break;
                    case "3": AdminApplyInterest();  break;
                    case "4": AdminSearchAccounts(); break;
                    case "5": return;
                    default:  PrintError("Invalid option."); break;
                }
            }
        }

        static void AdminListAccounts()
        {
            Console.Clear();
            PrintHeader("ALL ACCOUNTS");

            if (!_bank.Accounts.Any()) { Console.WriteLine("  No accounts found."); Pause(); return; }

            Console.WriteLine($"  {"#",-4} {"ACCOUNT NO.",-14} {"NAME",-25} {"TYPE",-10} {"BALANCE",12}  {"STATUS"}");
            PrintLine();

            int i = 1;
            foreach (var a in _bank.Accounts)
            {
                Console.WriteLine($"  {i++,-4} {a.AccountNumber,-14} {a.FullName,-25} {a.AccountType,-10} {a.Balance,12:C}  {a.Status}");
            }

            PrintLine();
            Console.WriteLine($"  Total on deposit: {_bank.TotalDeposits:C}");
            Pause();
        }

        static void AdminSummaryReport()
        {
            Console.Clear();
            Console.WriteLine(_bank.GenerateSummaryReport());
            Pause();
        }

        static void AdminApplyInterest()
        {
            Console.Clear();
            PrintHeader("APPLY MONTHLY INTEREST");
            Console.Write("  Apply interest to all active accounts? [Y/N]: ");
            if (Console.ReadLine()?.Trim().ToUpper() != "Y") return;

            _bank.ApplyMonthlyInterest();
            PrintSuccess("Monthly interest applied to all active accounts!");
            Pause();
        }

        static void AdminSearchAccounts()
        {
            Console.Clear();
            PrintHeader("SEARCH ACCOUNTS");
            string query = Prompt("  Search by name or account number: ");
            var results = _bank.SearchAccounts(query);

            if (!results.Any()) { PrintError("No accounts found."); Pause(); return; }

            Console.WriteLine($"\n  Found {results.Count} result(s):\n");
            foreach (var a in results)
                Console.WriteLine($"  {a.AccountNumber}  {a.FullName,-25}  {a.AccountType,-10}  {a.Balance:C}  [{a.Status}]");

            Pause();
        }

        // ─────────────────────────────────────────────
        //  HELPER METHODS
        // ─────────────────────────────────────────────

        static string Prompt(string label)
        {
            Console.Write(label);
            return Console.ReadLine()?.Trim() ?? "";
        }

        static decimal PromptDecimal(string label)
        {
            Console.Write(label);
            if (!decimal.TryParse(Console.ReadLine(), out decimal value) || value <= 0)
                throw new FormatException("Please enter a valid positive amount.");
            return value;
        }

        static string PromptPin(string label)
        {
            Console.Write(label);
            string pin = "";
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace && pin.Length > 0)
                {
                    pin = pin.Substring(0, pin.Length - 1);
                    Console.Write("\b \b");
                }
                else if (char.IsDigit(key.KeyChar) && pin.Length < 4)
                {
                    pin += key.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return pin;
        }

        static void PrintBalance() =>
            Console.WriteLine($"  Current Balance: {_currentAccount?.Balance:C}\n");

        static void PrintLine() =>
            Console.WriteLine("  " + new string('─', 60));

        static void PrintHeader(string title)
        {
            Console.WriteLine();
            PrintLine();
            SetColor(ConsoleColor.DarkYellow);
            Console.WriteLine($"  ◆  {title}");
            ResetColor();
            PrintLine();
            Console.WriteLine();
        }

        static void PrintSuccess(string msg)
        {
            SetColor(ConsoleColor.Green);
            Console.WriteLine($"\n  ✓  {msg}");
            ResetColor();
        }

        static void PrintError(string msg)
        {
            SetColor(ConsoleColor.Red);
            Console.WriteLine($"\n  ✗  ERROR: {msg}");
            ResetColor();
        }

        static void Pause()
        {
            Console.WriteLine("\n  Press any key to continue...");
            Console.ReadKey(true);
        }

        static void SetColor(ConsoleColor color) => Console.ForegroundColor = color;
        static void ResetColor() => Console.ResetColor();

        // ─────────────────────────────────────────────
        //  SEED DATA (for demo/testing)
        // ─────────────────────────────────────────────
        static void SeedSampleData()
        {
            try
            {
                var s = _bank.OpenAccount("Maria", "Santos", "1111", "savings", 15000m);
                s.Deposit(5000m, "Monthly salary");
                s.Withdraw(1200m, "Grocery shopping");

                var c = _bank.OpenAccount("Jose", "Reyes", "2222", "checking", 8500m);
                c.Deposit(2000m, "Freelance payment");
                c.Withdraw(500m, "Utility bills");

                _bank.Transfer(s.AccountNumber, c.AccountNumber, 1000m);
            }
            catch { /* silently skip seed errors */ }
        }
    }
}
