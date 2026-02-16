using System.Security.Principal;

namespace BankManagementAPI
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //CurrentAccount obj = new CurrentAccount(0.3, 20000.00, 1001, "Parth Panchal", 120000.00, "Current", "account Open and deposit");
            //obj.GetAccountDetails(1001);
            //CurrentAccount obj_2 = new CurrentAccount(0.3, 20000.00, 1002, "Parth Panchal 2", 50000.00, "Current", "account Open and deposit");
            //obj_2.GetAccountDetails(1002);

            //obj.TransferFunds(1001, 1002, 140000.00);
            //obj.GetAccountDetails(1001);
            //obj_2.GetAccountDetails(1002);

            //obj.WithDraw(1001, 140000.00);
            //obj.GetAccountDetails(1001);

            byte action = 7;

            SavingAccount savingAccountObject = new SavingAccount();
            CurrentAccount currentAccountObject = new CurrentAccount();

            void BankWelcomeScreen()
            {

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("----- Welcome to Weblineindia Bank -----");
                Console.WriteLine("----------------------------------------\n");

                Console.WriteLine();

                Console.WriteLine("Please Enter your account action from below options.");

                Console.WriteLine();

                Console.WriteLine("\n1. Open a new Saving Account." +
                    "\n2. Open a new Current Account." +
                    "\n3. View your Account." +
                    "\n4. Transfer Fund." +
                    "\n5. Deposite." +
                    "\n6. Withdraw." +
                    "\n7. View all Transactions." +
                    "\n8. Exit");

                Console.Write("\nYour Account Action : ");
                action = Byte.Parse(Console.ReadLine());
            }

            void WrongInput()
            {

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("----- Invalid account action : 400 -----");
                Console.WriteLine("----------------------------------------\n");

                BankWelcomeScreen();
            }

            void CreateSavingAccount()
            {

                double interestRate = 0.3;
                string accountType = "Saving";

                try
                {

                    Console.WriteLine("\n");

                    Console.Write("\nEnter Account Number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    Console.Write("\nEnter Account Holder Name: ");
                    string accountName = Console.ReadLine();

                    Console.Write("\nEnter Amount to Deposit: ");
                    double accountBalance = double.Parse(Console.ReadLine());

                    Console.Write("\nEnter Reference Note: ");
                    string referenceNote = Console.ReadLine();

                    savingAccountObject = new SavingAccount(interestRate, accountNumber, accountName, accountBalance, accountType, referenceNote);

                    Console.WriteLine("\n");
                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            void CreateCurrentAccount()
            {

                double interestRate = 0.3;
                double overdraftLimit = 20000.00;
                string accountType = "Current";

                try
                {

                    Console.WriteLine("\n");

                    Console.Write("\nEnter Account Number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    Console.Write("\nEnter Account Holder Name: ");
                    string accountName = Console.ReadLine();

                    Console.Write("\nEnter Amount to Deposit: ");
                    double accountBalance = double.Parse(Console.ReadLine());

                    Console.Write("\nEnter Reference Note: ");
                    string referenceNote = Console.ReadLine();

                    currentAccountObject = new CurrentAccount(interestRate, overdraftLimit, accountNumber, accountName, accountBalance, accountType, referenceNote);
                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            void ViewAccountDetails()
            {
                try
                {

                    Console.Write("\nEnter your account number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    var account = BankDB.BankRepository.Where(acc => acc.AccountNumber == accountNumber).FirstOrDefault();

                    if (account == null)
                    {
                        savingAccountObject.AccountNotFound();
                        return;
                    }

                    if (account.AccountType == "Saving")
                    {
                        savingAccountObject.GetAccountDetails(accountNumber);
                    }

                    if (account.AccountType == "Current")
                    {
                        currentAccountObject.GetAccountDetails(accountNumber);
                    }

                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            void TransferFunds()
            {

                try
                {

                    Console.WriteLine("\n-------------------------------------");
                    Console.WriteLine("Transfer money from your bank account");
                    Console.WriteLine("-------------------------------------\n");

                    Console.Write("Enter Your Bank Account Number: ");
                    int senderAccountNumber = int.Parse(Console.ReadLine());

                    var senderAccount = BankDB.BankRepository.Where(acc => acc.AccountNumber == senderAccountNumber).FirstOrDefault();

                    if (senderAccount == null)
                    {
                        savingAccountObject.AccountNotFound();
                        return;
                    }

                    Console.Write("\nEnter Recipient Account Number: ");
                    var recipientAccountNumber = int.Parse(Console.ReadLine());

                    var recipientAccount = BankDB.BankRepository.Where(acc => acc.AccountNumber == recipientAccountNumber).FirstOrDefault();

                    if (recipientAccount == null)
                    {
                        savingAccountObject.AccountNotFound();
                        return;
                    }

                    Console.Write("\nEnter Amount to Transfer: ");
                    double amountToTransfer = double.Parse(Console.ReadLine());

                    Console.Write("\nEnter a note: ");
                    string referenceNote = Console.ReadLine();

                    if (senderAccount.AccountType == "Saving")
                    {
                        savingAccountObject.TransferFunds(senderAccountNumber, recipientAccountNumber, amountToTransfer, referenceNote);
                    }

                    if (senderAccount.AccountType == "Current")
                    {
                        currentAccountObject.TransferFunds(senderAccountNumber, recipientAccountNumber, amountToTransfer, referenceNote);
                    }

                    Console.WriteLine("\n");
                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            void Deposit()
            {
                try
                {
                    Console.WriteLine("\n--------------------------------");
                    Console.WriteLine("Deposit money to your bank account");
                    Console.WriteLine("----------------------------------\n");

                    Console.Write("\nEnter Your Bank Account Number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    var account = BankDB.BankRepository.Where(acc => acc.AccountNumber == accountNumber).FirstOrDefault();

                    if (account == null)
                    {
                        savingAccountObject.AccountNotFound();
                        return;
                    }

                    Console.Write("\nEnter Amount to Deposit: ");
                    double depositAmount = double.Parse(Console.ReadLine());

                    Console.Write("\nEnter a note: ");
                    string referenceNote = Console.ReadLine();

                    if (account.AccountType == "Saving")
                    {
                        savingAccountObject.Depostit(accountNumber, depositAmount, referenceNote);
                    }

                    if (account.AccountType == "Current")
                    {
                        currentAccountObject.Depostit(accountNumber, depositAmount, referenceNote);
                    }

                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            void Withdraw()
            {
                try
                {
                    Console.WriteLine("\n--------------------------------");
                    Console.WriteLine("Withdraw money from your bank account");
                    Console.WriteLine("----------------------------------\n");

                    Console.Write("\nEnter Your Bank Account Number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    var account = BankDB.BankRepository.Where(acc => acc.AccountNumber == accountNumber).FirstOrDefault();

                    if (account == null)
                    {
                        savingAccountObject.AccountNotFound();
                        return;
                    }

                    Console.Write("\nEnter Amount to Withdraw: ");
                    double withdeawAmount = double.Parse(Console.ReadLine());

                    Console.Write("\nEnter a note: ");
                    string referenceNote = Console.ReadLine();


                    if (account.AccountType == "Saving")
                    {
                        savingAccountObject.WithDraw(accountNumber, withdeawAmount, referenceNote);
                    }

                    if (account.AccountType == "Current")
                    {
                        currentAccountObject.WithDraw(accountNumber, withdeawAmount, referenceNote);
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            void ViewAllTransactions()
            {
                try
                {
                    Console.WriteLine("\n--------------------------------");
                    Console.WriteLine("View All Transaction");
                    Console.WriteLine("----------------------------------\n");

                    Console.Write("\nEnter Your Bank Account Number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    var account = BankDB.BankRepository.Where(acc => acc.AccountNumber == accountNumber).FirstOrDefault();

                    if (account == null)
                    {
                        savingAccountObject.AccountNotFound();
                        return;
                    }

                    var transactions = TransactionHistoryDB.TransactionHistoryRepository.Where(acc => acc.AccountNumber == accountNumber);

                    foreach (var transaction in transactions)
                    {
                        Console.WriteLine("\n----------------------");
                        Console.WriteLine($"Account Name: {transaction.AccountName}");
                        Console.WriteLine($"Account Number: {transaction.AccountNumber}");
                        Console.WriteLine($"Account Balance: {transaction.Balance}");
                        Console.WriteLine($"Account Type: {transaction.AccountType}");
                        Console.WriteLine($"Reference Note: {transaction.ReferenceNote}");
                        Console.WriteLine("----------------------");
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine("\n---------------------------------");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("---------------------------------\n");

                    CreateSavingAccount();
                }
            }

            bool isLoggedIn = true;

            while (isLoggedIn)
            {
                BankWelcomeScreen();

                switch (action)
                {
                    case 1:
                        CreateSavingAccount();
                        break;
                    case 2:
                        CreateCurrentAccount();
                        break;
                    case 3:
                        ViewAccountDetails();
                        break;
                    case 4:
                        TransferFunds();
                        break;
                    case 5:
                        Deposit();
                        break;
                    case 6:
                        Withdraw();
                        break;
                    case 7:
                        ViewAllTransactions();
                        break;
                    case 8:
                        isLoggedIn = false;
                        break;
                    default:
                        WrongInput();
                        break;
                }

            }

        }
    }
}
