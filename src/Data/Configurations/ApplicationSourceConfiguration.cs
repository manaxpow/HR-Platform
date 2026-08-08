using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ApplicationSourceConfiguration : IEntityTypeConfiguration<ApplicationSource>
{
    public void Configure(EntityTypeBuilder<ApplicationSource> builder)
    {
        builder.HasKey(x => x.Id);
    }
}
