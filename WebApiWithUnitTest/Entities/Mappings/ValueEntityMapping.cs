using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace WebApiWithUnitTest.Entities.Mappings
{
    public class ValueEntityMapping : IEntityTypeConfiguration<Value>
    {
        public void Configure(EntityTypeBuilder<Value> builder)
        {
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasValueGenerator<GuidValueGenerator>();

            builder.Property(p => p.Type)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }
}
