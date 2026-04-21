using GamesApp.Models.GameModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamesApp.Data.Configurations
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.ToTable("Games");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Id)
                .ValueGeneratedOnAdd();

            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(g => g.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(g => g.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(g => g.Quantity)
                .HasDefaultValue(0);

            builder.Property(g => g.ImageUrl)
                .IsRequired();

            builder.Property(g => g.Price)
                .HasColumnType("decimal(8,2)");

            builder.Property(g => g.Editor)
                .IsRequired()
                .HasMaxLength(50);

            // Relation vers User (optionnelle) — met la FK UserId et conserve les jeux si user supprimé
            builder.HasOne(g => g.User)
                   .WithMany(u => u.MyGames)
                   .HasForeignKey(g => g.UserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
