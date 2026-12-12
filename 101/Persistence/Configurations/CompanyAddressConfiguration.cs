using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using _101.Infrastructure.DesignPatterns.Repository;

namespace _101.Persistence.Configurations;

public sealed class CompanyAddressConfiguration : IEntityTypeConfiguration<CompanyAddress>
{
    public void Configure(EntityTypeBuilder<CompanyAddress> builder)
    {
        builder.HasKey(address => address.Id);
        builder.Property(address => address.Id).UseIdentityColumn();
        builder.HasOne<Company>()
            .WithMany(company => company.Addresses)
            .HasForeignKey(address => address.CompanyId)
            .IsRequired();
    }
}
