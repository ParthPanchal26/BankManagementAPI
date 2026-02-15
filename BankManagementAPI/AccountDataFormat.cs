using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementAPI
{
    public class AccountDataFormat
    {
        public required int AccountNumber { get; set; }
        public required string AccountName { get; set; }
        public required double Balance { get; set; }
        public required string AccountType { get; set; }
        public string ReferenceNote { get; set; }
    }
}
