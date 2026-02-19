using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.Models;
using System.Reflection.Emit;

namespace pokemonPocketTrackerBank.Properties
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<BaseCard> Cards => Set<BaseCard>();
        public DbSet<Extension> Extensions => Set<Extension>();
        public DbSet<Serie> Series => Set<Serie>();

        public DbSet<Player> Players => Set<Player>();
        public DbSet<PlayerCard> PlayerCards => Set<PlayerCard>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<BaseCard>()
                .HasDiscriminator<string>("CardType")
                .HasValue<PokemonCard>("Pokemon")
                .HasValue<TrainerCard>("Trainer");

            modelBuilder.Entity<Extension>()
                .HasOne(e => e.Serie)
                .WithMany(s => s.Extensions)
                .HasForeignKey(e => e.SerieId);

            modelBuilder.Entity<PlayerCard>()
            .HasKey(pc => new { pc.PlayerId, pc.CardId });

            // One card model can be owned by several players
            modelBuilder.Entity<PlayerCard>()
                .HasOne(pc => pc.Player)
                .WithMany(p => p.Inventory)
                .HasForeignKey(pc => pc.PlayerId);

            //One player can own only once each model of card
            modelBuilder.Entity<PlayerCard>()
                .HasOne(pc => pc.Card)
                .WithMany()
                .HasForeignKey(pc => pc.CardId);


        }
    }
}
