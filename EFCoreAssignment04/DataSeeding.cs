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
    internal class DataSeeding
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.Migrate();

            //Managers
            if (!context.Set<Manager>().Any())
            {
                var managers = new List<Manager>
                {
                    new Manager
                    {
                        FullName = "Mohamed Hassan",
                        PhoneNumber = "01000000001",
                        Email = "manager1@gmail.com",
                        HireDate = new DateOnly(2020, 1, 1)
                    },
                    new Manager
                    {
                        FullName = "Ali Mahmoud",
                        PhoneNumber = "01000000002",
                        Email = "manager2@gmail.com",
                        HireDate = new DateOnly(2021, 2, 2)
                    }
                };

                context.AddRange(managers);
                context.SaveChanges();
            }

            //Branches
            if (!context.Set<Branch>().Any())
            {
                var managers = context.Set<Manager>().ToList();

                var branches = new List<Branch>
                {
                    new Branch
                    {
                        Name = "Main Branch",
                        Address = "Cairo",
                        PhoneNumber = "0222222222",
                        ManagerId = managers[0].Id
                    },
                    new Branch
                    {
                        Name = "Alex Branch",
                        Address = "Alex_Alex",
                        PhoneNumber = "0333333333",
                        ManagerId = managers[1].Id
                    },
                };

                context.AddRange(branches);
                context.SaveChanges();
            }

            //Customers
            if (!context.Set<Customer>().Any())
            {
                var customers = new List<Customer>
                {
                    new Customer
                    {
                        FullName = "Ahmed Mohamed",
                        PhoneNumber = "01012345678",
                        NationalId = "29801011234567",
                        CustomerType = CustomerType.Individual,
                        Adrress = "Cairo",
                        Email = "ahmed@gmail.com",
                        DateOfBirth = new DateOnly(1998, 1, 1)
                    },
                    new Customer
                    {
                        FullName = "Sara Ali",
                        PhoneNumber = "01198765432",
                        NationalId = "29902021234567",
                        CustomerType = CustomerType.Businesses,
                        Adrress = "Alex",
                        Email = "sara@gmail.com",
                        DateOfBirth = new DateOnly(1999, 2, 2)
                    }
                };

                context.AddRange(customers);
                context.SaveChanges();
            }

            //Accounts
            if (!context.Set<Account>().Any())
            {
                var branch = context.Set<Branch>().First();
                var customers = context.Set<Customer>().ToList();

                var account = new Account
                {
                    CurrentBalance = 5000,
                    AccountType = AccountType.Savings,
                    OpeningDate = DateTime.Now,
                    BranchId = branch.Code
                };

                context.Add(account);
                context.SaveChanges();

                //Many-to-Many (AccountCustomer)
                var accountCustomer = new AccountCustomer
                {
                    AccountId = account.AccountNumber,
                    CustomerId = customers[0].Id
                };

                context.Add(accountCustomer);
                context.SaveChanges();
            }
        }
    }
}
