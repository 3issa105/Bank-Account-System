namespace BankAccountSystem
{
    internal class BankSystem
    {
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public int AccountNumber { get; set; }
        public string AccountCurrency { get; set; }
        public decimal Balance { get; private set; } = 9500;
        public BankSystem(string bankName, string branchName, string branchAddress, string accountCurrency)
        {
            BankName = bankName;
            BranchName = branchName;
            BranchAddress = branchAddress;
            AccountCurrency = accountCurrency;
        }

        public void StartApp()
        {
            Console.WriteLine($"Welcome to {BankName}");
            Console.WriteLine("Enter Your AccountNumber");
            AccountNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Your Choice");
            Console.WriteLine("1- Deposit");
            Console.WriteLine("2- Withdraw");
            Console.WriteLine("======================");
            int CustomerChoice = int.Parse(Console.ReadLine());

            ExecuteTransaction(CustomerChoice);
        }
        public void ExecuteTransaction(int CustomerChoice)
        {
            if (CustomerChoice == 1)
            {
                Console.WriteLine("Enter Your Deposit Amount");
                decimal DepAmount = decimal.Parse(Console.ReadLine());
                Deposit(DepAmount);
            }
            else if (CustomerChoice == 2)
            {
                Console.WriteLine("Enter Your Amount To Withdraw");
                decimal WithDrawalAmount = decimal.Parse(Console.ReadLine());
                WithDraw(WithDrawalAmount);
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }
        }

        public void Deposit(decimal DepAmount)
        {
            if (DepAmount > 0)
            {
                Balance += DepAmount;
                Console.WriteLine($"Your Deposit is Accepted, Your New Balance is {Balance} {AccountCurrency}");
            }
            else
            {
                Console.WriteLine("Sorry Your Amount Cannot Be Deposited");
            }
            Console.WriteLine("========================");
        }

        public void WithDraw(decimal WithDrawalAmount)
        {
            if (WithDrawalAmount <= 0)
            {
                Console.WriteLine("Invalid Amount! Please enter a positive number.");
            }
            else if (WithDrawalAmount > Balance)
            {
                Console.WriteLine($"Sorry! Your Balance {Balance} {AccountCurrency} is not enough");
            }
            else
            {
                Balance -= WithDrawalAmount;
                Console.WriteLine($"Your transaction {WithDrawalAmount} {AccountCurrency} was accepted, Your Balance Now is {Balance} {AccountCurrency}");
            }
            Console.WriteLine("========================");
        }

        public void EndApp()
        {
            Console.WriteLine($"Thanks For Using {BankName}, {BranchName} located in {BranchAddress}");
            Console.WriteLine("========================");
        }

    }
}
