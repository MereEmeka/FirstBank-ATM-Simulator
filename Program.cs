using System;
using System.Linq;
using FirstBank.ATM.Helpers;
using FirstBank.ATM.Repositories;
using FirstBank.ATM.Services;

namespace FirstBank.ATM;

class Program
{
    static void Main()
    {
        //FBN Branding Theme
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.Clear();

        //Dependency Injection
        var repository = new InMemoryAtmRepository();
        var sessionService = new AtmSessionService(repository, repository);
        var transactionService = new TransactionService(repository);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== FirstBank ATM SIMULATOR ===");
            Console.Write("Enter Card Number (or 'exit' to quit): ");
            string card = Console.ReadLine() ?? "";

            if (card.ToLower() == "exit") Environment.Exit(0);

            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine() ?? "";

            try
            {
                //This tells the sessionService to check security
                if (sessionService.Authenticate(card, pin))
                {
                    RunMainMenu(sessionService, transactionService);
                }
                else
                {
                    ConsoleDisplayHelper.PrintError("Authentication failed. Card Not Found.");
                }
            }
            catch (Exception ex)
            {
                //This catches errors like card blockage or wrong pins
                ConsoleDisplayHelper.PrintError(ex.Message);
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    static void RunMainMenu(AtmSessionService session, TransactionService transaction)
    {
        bool active = true;

        while (active && session.CurrentAccount != null && session.CurrentCard != null)
        {
            Console.Clear();
            Console.WriteLine($"Welcome, {session.CurrentAccount.AccountHolderName}!");
            Console.WriteLine($"1. Check Balance");
            Console.WriteLine($"2. Withdraw Cash");
            Console.WriteLine($"3. Transfer Amount");
            Console.WriteLine($"4. Mini Statement");
            Console.WriteLine($"5. Change PIN");
            Console.WriteLine($"0. Exit / Eject Card");
            Console.Write("\nSelect an option: ");

            var input = Console.ReadLine();

            try
            {
                switch (input)
                {
                    case "1":
                        Console.WriteLine($"\nAvailable Balance: NGN{session.CurrentAccount.Balance:N2}");
                        break;

                    case "2":
                        Console.WriteLine("\nEnter amount to withdraw: NGN");
                        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                        {
                            transaction.WithdrawCash(session.CurrentAccount, amount);
                            ConsoleDisplayHelper.PrintSuccess("Please take your cash.");
                            OfferReceipt(amount, session.CurrentAccount.Balance);
                        }
                        else
                        {
                            ConsoleDisplayHelper.PrintError("Invalid amount format. Numbers only");
                        }
                        break;

                    case "3":
                        Console.Write("Enter Destination Account Number: ");
                        string destAccount = Console.ReadLine() ?? "";

                        Console.Write("Enter amount to transfer: NGN");
                        if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                        {
                            try
                            {
                                //Passes the Account directly instead of the Card Number
                                transaction.Transfer(session.CurrentAccount, destAccount, transferAmount);
                                ConsoleDisplayHelper.PrintSuccess($"You have successfully transferred NGN{transferAmount:N2} to {destAccount}");
                                OfferReceipt(transferAmount, session.CurrentAccount.Balance);
                            }
                            catch (Exception transferEx) 
                            {
                                ConsoleDisplayHelper.PrintError($"Transfer Failed: {transferEx.Message}");
                            }
                        }
                        else
                        {
                            ConsoleDisplayHelper.PrintError("Invalid amount entered");
                        }
                        break;

                    case "4":
                        Console.WriteLine("\n--- MINI STATEMENT (Last 5 Transactions) ---");
                        //Follows the Order of Newest transactions first
                        var recentTransactions = session.CurrentAccount.TransactionHistory
                            .OrderByDescending(t => t.TimeStamp)
                            .Take(5)
                            .ToList();
                        if (recentTransactions.Count == 0)
                        {
                            Console.WriteLine("No recent transactions.");
                        }
                        else
                        {
                            foreach (var trans in recentTransactions)
                            {
                                Console.WriteLine($"{trans.TimeStamp.ToLocalTime():g}");
                                Console.WriteLine($"Transaction Type: {trans.Type}");
                                Console.WriteLine($"Amount: NGN{trans.Amount:N2}");
                                Console.WriteLine($"Bal: NGN{trans.BalanceAfterTransaction:N2}");
                                Console.WriteLine("--------------------------------------");
                            }
                        }
                        break;

                    case "5":
                        Console.Write("Enter your OLD PIN: ");
                        string oldPin = Console.ReadLine() ?? "";

                        Console.Write("Enter your NEW PIN: ");
                        string newPin = Console.ReadLine() ?? "";

                        try
                        {
                            session.ChangePin(session.CurrentCard.CardNumber, oldPin, newPin);
                            ConsoleDisplayHelper.PrintSuccess("PIN Changed Successfully!");
                        }
                        catch (Exception pinEx) 
                        {
                            ConsoleDisplayHelper.PrintError($"Failed to change PIN: {pinEx.Message}");
                        }
                        break;

                    case "0":
                        session.Logout();
                        active = false;
                        ConsoleDisplayHelper.PrintSuccess("Card ejected. Thank you for banking with FirstBank!");
                        break;

                    default:
                        ConsoleDisplayHelper.PrintError("Invalid option selected.");
                        break;
                }
            }
            catch (Exception ex) 
            {
                //This is used to catch Daily Limit, Insufficient Funds and Minimum withdrawal errors!
                ConsoleDisplayHelper.PrintError(ex.Message);
            }

            if (active)
            {
                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }
    }

    static void OfferReceipt(decimal amount, decimal balance)
    {
        Console.Write("Do you want to print a receipt? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            Console.WriteLine("\n--- RECEIPT ---");
            Console.WriteLine($"Amount Withdrawn/Transferred: NGN{amount:N2}");
            Console.WriteLine($"Available Balance: NGN{balance:N2}");
            Console.WriteLine("---------------");
        }
    }
}