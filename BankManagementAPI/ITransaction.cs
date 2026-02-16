using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementAPI
{
    interface ITransaction
    {
        public int TransferFunds(int senderAccountNumber, int receiverAccountNumber, double fundTransferAmount, string referenceNote);
        public void PrintTransactionReceipt(int senderAccountNumber, int receiverAccountNumber, double fundTransferAmount, double deductionAmount);
    }
}
