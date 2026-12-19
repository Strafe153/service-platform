using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users.Domain.Aggregates.DeleteProfilePictureMessage;

namespace Users.Infrastructure.Configurations;

public class DeleteProfilePictureMessageConfiguration : IEntityTypeConfiguration<DeleteProfilePictureMessage>
{
    public void Configure(EntityTypeBuilder<DeleteProfilePictureMessage> builder)
    {
        builder.Property(m => m.Id).HasMaxLength(DeleteProfilePictureMessage.IdLength);

        builder.HasIndex(m => m.CreatedAt);
    }
}
