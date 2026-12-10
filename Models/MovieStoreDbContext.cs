using Microsoft.EntityFrameworkCore;

namespace MovieStoreApi.Models
{
    public class MovieStoreDbContext : DbContext
    {
        public MovieStoreDbContext(DbContextOptions<MovieStoreDbContext> options)
            : base(options)
        {
        }

        public DbSet<Genre> Genres { get; set; }
        public DbSet<Director> Directors { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Director)
                .WithMany(d => d.Movies)
                .HasForeignKey(m => m.DirectorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Movie)
                .WithMany(m => m.Sales)
                .HasForeignKey(s => s.MovieId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { GenreId = 1, Name = "Ciencia Ficción", Description = "Películas futuristas, viajes espaciales y tecnología avanzada." },
                new Genre { GenreId = 2, Name = "Acción", Description = "Películas de alto ritmo, persecuciones y secuencias de combate." }
            );

            modelBuilder.Entity<Director>().HasData(
                new Director { DirectorId = 1, Name = "Christopher Nolan", Nationality = "Británica" },
                new Director { DirectorId = 2, Name = "Denis Villeneuve", Nationality = "Canadiense" }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie { MovieId = 1, Title = "Inception", ReleaseYear = 2010, Price = 299.00m, Stock = 50, Format = "4K UHD", GenreId = 1, DirectorId = 1 },
                new Movie { MovieId = 2, Title = "Dune: Part Two", ReleaseYear = 2024, Price = 349.00m, Stock = 40, Format = "Blu-ray", GenreId = 1, DirectorId = 2 }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, FullName = "Carlos Mendoza", Email = "carlos.mendoza@correo.com", Phone = "4151234567" }
            );
        }
    }
}
