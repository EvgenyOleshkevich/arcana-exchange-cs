using arcana_exchange_cs.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace arcana_exchange_cs.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Player> Players => Set<Player>();

    public DbSet<Card> Cards => Set<Card>();

    public DbSet<PlayerCard> PlayerCards => Set<PlayerCard>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurePlayer(modelBuilder);
        ConfigureCard(modelBuilder);
        ConfigurePlayerCard(modelBuilder);
    }

    private static void ConfigurePlayer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("players");

            entity.HasKey(p => p.PlayerId);

            entity.Property(p => p.PlayerId)
                .HasColumnName("player_id");

            entity.Property(p => p.Name)
                .HasColumnName("name")
                .IsRequired();

            entity.Property(p => p.AvatarPath)
                .HasColumnName("avatar_path");

            entity.Property(p => p.VerificationCode)
                .HasColumnName("verification_code");

            entity.Property(p => p.Server)
                .HasColumnName("server")
                .HasConversion<string>()
                .IsRequired();

            entity.Property(p => p.CountCards)
                .HasColumnName("count_cards");

            entity.Property(p => p.ProfileUpdatedAt)
                .HasColumnName("profile_updated_at")
                .HasColumnType("timestamp without time zone");

            entity.Property(p => p.CardsUpdatedAt)
                .HasColumnName("cards_updated_at")
                .HasColumnType("timestamp without time zone");
        });
    }

    private static void ConfigureCard(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Card>(entity =>
        {
            entity.ToTable("cards");

            entity.HasKey(c => c.CardId);

            entity.Property(c => c.CardId)
                .HasColumnName("card_id");

            entity.Property(c => c.NameRu)
                .HasColumnName("name_ru")
                .IsRequired();

            entity.Property(c => c.NameEn)
                .HasColumnName("name_en")
                .IsRequired();

            entity.Property(c => c.ImageUrl)
                .HasColumnName("image_url");

            entity.Property(c => c.ExternalImageCode)
                .HasColumnName("external_image_code");

            entity.Property(c => c.CountWanted)
                .HasColumnName("count_wanted");

            entity.Property(c => c.CountOwned)
                .HasColumnName("count_owned");

            entity.Property(c => c.CountOffered)
                .HasColumnName("count_offered");
        });
    }

    private static void ConfigurePlayerCard(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerCard>(entity =>
        {
            entity.ToTable("player_cards");

            entity.HasKey(pc => new
            {
                pc.PlayerId,
                pc.CardId
            });

            entity.Property(pc => pc.PlayerId)
                .HasColumnName("player_id");

            entity.Property(pc => pc.CardId)
                .HasColumnName("card_id");

            entity.Property(pc => pc.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            entity.HasOne(pc => pc.Player)
                .WithMany()
                .HasForeignKey(pc => pc.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pc => pc.Card)
                .WithMany()
                .HasForeignKey(pc => pc.CardId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}