using EFCoreAssignment04.Models;
using EFCoreAssignment04.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Configurations
{
    internal class AccountCustomerConfig : IEntityTypeConfiguration<AccountCustomer>
    {
        public void Configure(EntityTypeBuilder<AccountCustomer> builder)
        {
            builder.HasKey(ac => new { ac.AccountId , ac.CustomerId });

            builder.Property(ac => ac.OwnershipStartDate).HasColumnName("FirstCreationAt")
                                                         .HasDefaultValueSql("GETDATE()");

            builder.Property(ac => ac.OwnershipType).HasDefaultValue(OwnershipType.PrimaryHolder);
            builder.Property(ac => ac.AccountStatus).HasDefaultValue(AccountStatus.Active);
        }
    }
}
