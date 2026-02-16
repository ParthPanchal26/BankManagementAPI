using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace BankManagementAPI
{
    public class CurrentAccount : BankAccount, ITransaction
    {
		private double _overdraftLimit;

		public double OverdraftLimit
		{
			get { return _overdraftLimit; }
			set { _overdraftLimit = value; }
		}

        private double _interestRate;

        public double InterestRate
        {
            get { return _interestRate; }
            set { _interestRate = value; }
        }


        public CurrentAccount(double interestRate, double overdraftLimit, int accountNumber, string accountName, double accountBalance, string accountType = "Current", string referenceNote = "") : base(accountNumber, accountName, accountBalance, accountType, referenceNote)
		{
			this.OverdraftLimit = overdraftLimit;
            this.InterestRate = interestRate;
		}

        public CurrentAccount() : base()
        {
            
        }

        private void AccountNotFound()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine("----- Account Does not Exist -----");
            Console.WriteLine("----------------------------------");
        }

        public override int Depostit(int accountNumber, double depositAmount, string referenceNote = "")
        {
            try
            {

                if (depositAmount < 1)
                {
                    Console.WriteLine("----------------------------------");
                    Console.WriteLine("----- Can not diposit amount -----");
                    Console.WriteLine("----------------------------------");

                    return 0;
                }

                var accountIndex = BankDB.BankRepository.FindIndex(acc => acc.AccountNumber == accountNumber);

                if (accountIndex == -1) { AccountNotFound(); return 0; }

                var account = BankDB.BankRepository[accountIndex];
                account.Balance += depositAmount;
                account.ReferenceNote = referenceNote;
                BankDB.BankRepository[accountIndex] = account;

                var record = new AccountDataFormat
                {
                    AccountName = account.AccountName,
                    AccountNumber = account.AccountNumber,
                    Balance = account.Balance,
                    ReferenceNote = account.ReferenceNote,
                    AccountType = account.AccountType
                };
                TransactionHistoryDB.TransactionHistoryRepository.Add(record);

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine(ex.Message);
                Console.WriteLine("-----------------------------------");
                return 0;
            }
        }

        public override int WithDraw(int accountNumber, double withdrawAmount, string referenceNote = "")
        {
            try
            {
                var accountIndex = BankDB.BankRepository.FindIndex(acc => acc.AccountNumber == accountNumber);

                if (accountIndex == -1) { AccountNotFound(); return 0; }

                var account = BankDB.BankRepository[accountIndex];

                if ((account.Balance - withdrawAmount) < (-this.OverdraftLimit))
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("----- Can not withdraw amount -----");
                    Console.WriteLine("-----------------------------------");

                    return 0;
                }

                account.Balance -= withdrawAmount;
                account.ReferenceNote = referenceNote;
                BankDB.BankRepository[accountIndex] = account;

                var record = new AccountDataFormat
                {
                    AccountName = account.AccountName,
                    AccountNumber = account.AccountNumber,
                    Balance = account.Balance,
                    ReferenceNote = account.ReferenceNote,
                    AccountType = account.AccountType
                };
                TransactionHistoryDB.TransactionHistoryRepository.Add(record);

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine(ex.Message);
                Console.WriteLine("-----------------------------------");
                return 0;
            }
        }

        public override int GetAccountDetails(int accountNumber)
        {
            try
            {

                var account = BankDB.BankRepository.Where(acc => acc.AccountNumber == accountNumber).FirstOrDefault();

                if (account == null) { AccountNotFound(); return 0; }

                Console.WriteLine("\n-----------------------------------");
                Console.WriteLine($"|----- Account Details for {accountNumber}");
                Console.WriteLine("|-----------------------------------");
                Console.WriteLine($"|Account Name : {account.AccountName}");
                Console.WriteLine($"|Account Number : {account.AccountNumber}");
                Console.WriteLine($"|Account Balance: {account.Balance}");
                Console.WriteLine($"|Account Type : {account.AccountType}");
                Console.WriteLine($"|Reference Note : {account.ReferenceNote}");
                Console.WriteLine("-----------------------------------\n");

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine(ex.Message);
                Console.WriteLine("-----------------------------------");

                return 0;
            }
        }

        protected override double CalculateInterest(double fundTransferAmount, double DeductionTypeRate)
        {

            double deductionAmount = fundTransferAmount * ((DeductionTypeRate * 10) / 1000);

            return deductionAmount;
        }

        public int TransferFunds(int senderAccountNumber, int receiverAccountNumber, double fundTransferAmount, string referenceNote = "")
        {
            try
            {
                var senderAccountIndex = BankDB.BankRepository.FindIndex(acc => acc.AccountNumber == senderAccountNumber);

                if (senderAccountIndex == -1) { AccountNotFound(); return 0; }

                var receiverAccountIndex = BankDB.BankRepository.FindIndex(acc => acc.AccountNumber == receiverAccountNumber);

                if (receiverAccountIndex == -1) { AccountNotFound(); return 0; }

                var senderAccount = BankDB.BankRepository[senderAccountIndex];
                var senderAccountBalance = senderAccount.Balance;

                if ((senderAccountBalance + OverdraftLimit) < fundTransferAmount)
                {

                    Console.WriteLine("-------------------------------------");
                    Console.WriteLine("----- Insuficient bank balance -----");
                    Console.WriteLine("-------------------------------------");

                    return 0;
                }

                double deductionAmount = this.CalculateInterest(fundTransferAmount, InterestRate);
                var finalFundTransfer = fundTransferAmount - deductionAmount;
                senderAccount.Balance -= finalFundTransfer;
                senderAccount.ReferenceNote = referenceNote;
                BankDB.BankRepository[senderAccountIndex] = senderAccount;

                var record = new AccountDataFormat
                {
                    AccountName = senderAccount.AccountName,
                    AccountNumber = senderAccount.AccountNumber,
                    Balance = senderAccount.Balance,
                    ReferenceNote = senderAccount.ReferenceNote,
                    AccountType = senderAccount.AccountType
                };
                TransactionHistoryDB.TransactionHistoryRepository.Add(record);

                //var finalFundTransfer = this.CalculateInterest(fundTransferAmount, InterestRate);
                //senderAccount.Balance -= finalFundTransfer;
                //BankDB.BankRepository[senderAccountIndex] = senderAccount;

                var receiverAccount = BankDB.BankRepository[receiverAccountIndex];
                receiverAccount.Balance += finalFundTransfer;
                receiverAccount.ReferenceNote = referenceNote;
                BankDB.BankRepository[receiverAccountIndex] = receiverAccount;

                record = new AccountDataFormat
                {
                    AccountName = receiverAccount.AccountName,
                    AccountNumber = receiverAccount.AccountNumber,
                    Balance = receiverAccount.Balance,
                    ReferenceNote = receiverAccount.ReferenceNote,
                    AccountType = receiverAccount.AccountType
                };
                TransactionHistoryDB.TransactionHistoryRepository.Add(record);

                PrintTransactionReceipt(senderAccountNumber, receiverAccountNumber, finalFundTransfer, deductionAmount);

                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine(ex.Message);
                Console.WriteLine("-----------------------------------");
                return 0;
            }
        }

        public void PrintTransactionReceipt(int senderAccountNumber, int receiverAccountNumber, double finalFundTransfer, double deductionAmount)
        {

            var senderAccount = BankDB.BankRepository.Where(acc => acc.AccountNumber == senderAccountNumber).FirstOrDefault();

            Console.WriteLine("\n-----------------------------------");
            Console.WriteLine($"|----- Fund Transfer Receipt : {senderAccountNumber} -> {receiverAccountNumber}");
            Console.WriteLine("|-----------------------------------");
            Console.WriteLine($"|Sender Account Number : {senderAccountNumber}");
            Console.WriteLine($"|Receiver Account Number: {receiverAccountNumber}");
            Console.WriteLine($"|Sender Account Balance: {senderAccount.Balance}");
            Console.WriteLine($"|Transfered Fund: {finalFundTransfer}");
            Console.WriteLine($"|Deducted Interest: {deductionAmount}");
            Console.WriteLine("-----------------------------------\n");
        }
    }
}
