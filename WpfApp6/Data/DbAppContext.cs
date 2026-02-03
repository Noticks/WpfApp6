using Microsoft.EntityFrameworkCore;
using PhoneDatabaseApp.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;

namespace PhoneDatabaseApp.Data
{
    public class DbAppContext : DbContext
    {
        public DbSet<Phone> Телефон { get; set; }
        public DbSet<Company> Компания { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Замените строку подключения на свою
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=PhoneCatalogDB;Username=postgres;Password=your_password");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка таблицы Phone
            modelBuilder.Entity<Phone>(entity =>
            {
                entity.ToTable("Телефон");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).HasColumnName("Id");
                entity.Property(p => p.Title).HasColumnName("Title");
                entity.Property(p => p.CompanyId).HasColumnName("CompanyId");
                entity.Property(p => p.Price).HasColumnName("Price");

                // Настройка связи с Company
                entity.HasOne(p => p.Company)
                      .WithMany(c => c.Phones)
                      .HasForeignKey(p => p.CompanyId);
            });

            // Настройка таблицы Company
            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("Компания");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).HasColumnName("Id");
                entity.Property(c => c.Title).HasColumnName("Title");
                entity.Property(c => c.CEO).HasColumnName("CEO");
                entity.Property(c => c.Capital).HasColumnName("Capital");
            });
        }
    }
}
