namespace NexaBank.Models
{
    // ─────────────────────────────────────────────
    //  SavingsAccount — Inheritance from Account
    //  Higher interest, higher minimum balance
    // ─────────────────────────────────────────────
    public class SavingsAccount : Account
    {
        // Override abstract properties (Polymorphism)
        public override string AccountType    => "Savings";
        public override decimal InterestRate  => 2.5m;   // 2.5% per annum
        public override decimal MinimumBalance => 500m;

        public SavingsAccount(string firstName, string lastName, string pin, decimal initialDeposit)
            : base(firstName, lastName, pin, initialDeposit)
        {
            // Account number prefix for savings
            AccountNumber = "SAV" + AccountNumber.Substring(3);
        }
    }

    // ─────────────────────────────────────────────
    //  CheckingAccount — Inheritance from Account
    //  Lower interest, lower minimum, allows overdraft buffer
    // ─────────────────────────────────────────────
    public class CheckingAccount : Account
    {
        public override string AccountType    => "Checking";
        public override decimal InterestRate  => 0.5m;   // 0.5% per annum
        public override decimal MinimumBalance => 100m;

        public CheckingAccount(string firstName, string lastName, string pin, decimal initialDeposit)
            : base(firstName, lastName, pin, initialDeposit)
        {
            AccountNumber = "CHK" + AccountNumber.Substring(3);
        }
    }
}
