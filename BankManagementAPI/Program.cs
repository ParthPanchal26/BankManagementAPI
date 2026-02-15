namespace BankManagementAPI
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SavingAccount obj = new SavingAccount(0.3, 1001, "Parth Panchal", 120000.00, "Saving", "account Open and deposit");
            obj.GetAccountDetails(1001);
            SavingAccount obj_2 = new SavingAccount(0.3, 1002, "Parth Panchal 2", 50000.00, "Saving", "account Open and deposit");
            obj_2.GetAccountDetails(1002);

            obj.TransferFunds(1001, 1002, 20000.00);
            obj.GetAccountDetails(1001);
            obj.GetAccountDetails(1002);

            obj.Depostit(1001, 30000, "Added 30000 to account");
            obj.GetAccountDetails(1001);
            //bool isTrue = true;

            //while(true)
            //{

            //    Console.WriteLine("----------------------------------------");
            //    Console.WriteLine("----- Welcome to Weblineindia Bank -----");
            //    Console.WriteLine("----------------------------------------");

            //    Console.WriteLine();

            //    Console.WriteLine("Please Enter your choice from below options.");
            //    Console.WriteLine();

            //    Console.WriteLine("\n1. Open a new Saving Account." +
            //        "\n2. Open a new Current Account." +
            //        "\n3. View your Account." +
            //        "\n4. Transfer Fund." +
            //        "\n5. Deposite." +
            //        "\n6. Withdraw.");

            //    switch (choice)
            //    {
            //        default:
            //            isTrue = false;
            //    }

        //}
        }
    }
}
