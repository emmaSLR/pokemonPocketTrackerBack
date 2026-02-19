using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.Models;
using System.Reflection.Emit;

namespace pokemonPocketTrackerBank.Properties
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<BaseCardModel> Cards => Set<BaseCardModel>();
        public DbSet<ExtensionModel> Extensions => Set<ExtensionModel>();
        public DbSet<SerieModel> Series => Set<SerieModel>();

        public DbSet<PlayerModel> Players => Set<PlayerModel>();
        public DbSet<PlayerCardModel> PlayerCards => Set<PlayerCardModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<BaseCardModel>()
                .HasDiscriminator<string>("CardType")
                .HasValue<PokemonCardModel>("Pokemon")
                .HasValue<TrainerCardModel>("Trainer");

            modelBuilder.Entity<ExtensionModel>()
                .HasOne(e => e.Serie)
                .WithMany(s => s.Extensions)
                .HasForeignKey(e => e.SerieId);

            modelBuilder.Entity<PlayerCardModel>()
            .HasKey(pc => new { pc.PlayerId, pc.CardId });

            // One card model can be owned by several players
            modelBuilder.Entity<PlayerCardModel>()
                .HasOne(pc => pc.Player)
                .WithMany(p => p.Inventory)
                .HasForeignKey(pc => pc.PlayerId);

            //One player can own only once each model of card
            modelBuilder.Entity<PlayerCardModel>()
                .HasOne(pc => pc.Card)
                .WithMany()
                .HasForeignKey(pc => pc.CardId);


        }
    }
}
