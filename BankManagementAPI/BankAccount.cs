using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace BankManagementAPI
{
    public abstract class BankAccount
    {
        private int _accouontNumber;

        public int AccountNumber
        {
            get { return _accouontNumber; }
            set { _accouontNumber = value; }
        }

        private string _accountName;

        public string AccountName
        {
            get { return _accountName; }
            set { _accountName = value; }
        }

        private double _balance;

        public double Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }

        private string _accountType;

        public string AccountType
        {
            get { return _accountType; }
            set { _accountType = value; }
        }

        private string _referenceNote;

        public string ReferenceNote
        {
            get { return _referenceNote; }
            set { _referenceNote = value; }
        }

        protected BankAccount(int accNo, string accName, double balance, string acc_type, string referenceNote)
        {
            this.AccountNumber = accNo;
            this.AccountName = accName;
            this.Balance = balance;
            this.AccountType = acc_type;
            this.ReferenceNote = referenceNote;

            CreateAccount();
        }

        protected BankAccount()
        {
            
        }

        private void CreateAccount()
        {
            var acc = new AccountDataFormat
            {
                AccountName = this.AccountName,
                AccountNumber = this.AccountNumber,
                Balance = this.Balance,
                AccountType = this.AccountType,
                ReferenceNote = this.ReferenceNote
            };

            BankDB.BankRepository.Add(acc);
            var record = new AccountDataFormat
            {
                AccountName = acc.AccountName,
                AccountNumber = acc.AccountNumber,
                Balance = acc.Balance,
                ReferenceNote = acc.ReferenceNote,
                AccountType = acc.AccountType
            };
            TransactionHistoryDB.TransactionHistoryRepository.Add(record);
        }

        public abstract int Depostit(int accountNumber, double depositAmount, string referenceNote = "");
        public abstract int WithDraw(int accountName, double withdrawAmount, string referenceNote = "");
        public abstract int GetAccountDetails(int accountName);

        protected abstract double CalculateInterest(double fundTransferAmount, double DeductionTypeRate);

    }
}
