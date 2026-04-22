using EFCoreAssignment04.Models;
using EFCoreAssignment04.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04
{
    public static class CRUD
    {
        public static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number, try again.");
            }
        }
        public static string ReadRequired(string message)
        {
            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Field is required.");
            }
        }
        public static DateOnly ReadDate(string message)
        {
            DateOnly date;

            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();

                if (DateOnly.TryParse(input, out date))
                    return date;

                Console.WriteLine("Invalid date format! Use yyyy-MM-dd");
            }
        }
        public static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        public static void AddCustomer(ApplicationDbContext context)
        {
            Console.Clear();

            var newCustomer = new Customer
            {
                FullName = ReadRequired("Full Name: "),
                NationalId = ReadRequired("National ID: "),
                PhoneNumber = ReadRequired("Phone: "),
                Adrress = ReadRequired("Address: "),
                Email = ReadRequired("Email: "),
                DateOfBirth = ReadDate("DOB (yyyy-mm-dd): "),
                CustomerType = (CustomerType)ReadInt("Customer Type (1=Individual,2=Businesses): ")
            };

            context.Add(newCustomer);
            context.SaveChanges();
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Customer Added successfully! With Id {newCustomer.Id}");

            Pause();
        }
        public static void OpenAccount(ApplicationDbContext context)
        {
            Console.Clear();

            int branchId = ReadInt("Branch Code: ");
            int customerId = ReadInt("Customer Id: ");

            var branch = context.Branches.Find(branchId);
            var customer = context.Customers.Find(customerId);

            if (branch == null || customer == null)
            {
                Console.WriteLine("Branch or Customer not found!");
                Pause();
                return;
            }

            var account = new Account
            {
                AccountType = (AccountType)ReadInt("Account Type: (Savings = 1, Current = 2, Business = 3)"),
                CurrentBalance = (decimal)ReadInt("Balance : "),
                OpeningDate = DateTime.Now,
                BranchId = branchId
            };

            context.Add(account);
            context.SaveChanges();

            var relation = new AccountCustomer
            {
                AccountId = account.AccountNumber,
                CustomerId = customerId,
                OwnershipType = (OwnershipType)ReadInt("Ownership (1=PrimaryHolder,2=CoHolder): ")
            };

            context.Add(relation);
            context.SaveChanges();
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Account ( {account.AccountNumber} )Created successfully and Linked With Customer With Id ( {relation.CustomerId} )!");
            Pause();
        }
        public static void UpdateAccountStatus(ApplicationDbContext context)
        {
            Console.Clear();

            int accId = ReadInt("Account Number: ");
            int custId = ReadInt("Customer Id: ");

            var relation = context.AccountCustomers
                .FirstOrDefault(x => x.AccountId == accId && x.CustomerId == custId);

            if (relation == null)
            {
                Console.WriteLine("Relation not found!");
                Pause();
                return;
            }

            relation.AccountStatus = (AccountStatus)ReadInt("New Status : (Active = 1 , Closed =2) : ");

            context.SaveChanges();
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Status Updated To {relation.AccountStatus}!");
            Pause();
        }
        public static void RemoveAccount(ApplicationDbContext context)
        {
            Console.Clear();

            int accId = ReadInt("Account Number: ");
            int custId = ReadInt("Customer Id: ");

            var relation = context.AccountCustomers
                .FirstOrDefault(x => x.AccountId == accId && x.CustomerId == custId);

            if (relation == null)
            {
                Console.WriteLine("Not found!");
                Pause();
                return;
            }

            context.Remove(relation);
            context.SaveChanges();
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("Removed successfully!");
            Pause();
        }
        public static void ListCustomers(ApplicationDbContext context)
        {
            Console.Clear();

            Console.WriteLine("---- All Customers ----\n");

            var customers = context.Customers
                .Include(c => c.Accounts)
                    .ThenInclude(ac => ac.Account)
                        .ThenInclude(a => a.Branch)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})");

                if (!c.Accounts.Any())
                {
                    Console.WriteLine("   (no accounts)");
                }
                else
                {
                    foreach (var ac in c.Accounts)
                    {
                        var acc = ac.Account;

                        Console.WriteLine(
                            $"   {acc.AccountNumber}-{acc.AccountType,-10} " +
                            $"Balance: {acc.CurrentBalance,10:N2}   " +
                            $"{ac.OwnershipType,-8} {ac.AccountStatus,-7} " +
                            $"@ {acc.Branch?.Name}"
                        );
                    }
                }

                Console.WriteLine();
            }

            Pause();
        }
        public static bool ExitApp() => false;
        public static void ReadUserChoice(ApplicationDbContext context)
        {
            var input = (MainMenueOption)ReadInt("Enter Operation Number : ");

            switch (input)
            {
                case MainMenueOption.AddCustomer:
                    AddCustomer(context);
                    break;
                case MainMenueOption.OpenAccount:
                    OpenAccount(context);
                    break;
                case MainMenueOption.UpdateAccountStatus:
                    UpdateAccountStatus(context);
                    break;
                case MainMenueOption.RemoveAccount:
                    RemoveAccount(context);
                    break;
                case MainMenueOption.ListCustomers:
                    ListCustomers(context);
                    break;
                case MainMenueOption.Exit:
                    ExitApp();
                    break;
                default:
                    Console.WriteLine("Invalid option!");
                    Pause();
                    break;
            }
        }
        public static void MainMenue(ApplicationDbContext context)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("===== Banking System =====");
                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Open New Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account From Customer");
                Console.WriteLine("5. List Customers With Accounts");
                Console.WriteLine("6. Exit");

                Console.WriteLine("--------------------------------");
                ReadUserChoice(context);
            }
        }
    }
}
