using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ExamBicycle.AppModels
{
    public partial class BikeModelDb : DbContext
    {
        public BikeModelDb()
            : base("name=BikeModelDb")
        {
        }

        public virtual DbSet<Categories> Categories { get; set; }
        public virtual DbSet<Manufacter> Manufacter { get; set; }
        public virtual DbSet<Order_Items> Order_Items { get; set; }
        public virtual DbSet<Orders_import> Orders_import { get; set; }
        public virtual DbSet<Products_import> Products_import { get; set; }
        public virtual DbSet<Purpose> Purpose { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<Sizes_import> Sizes_import { get; set; }
        public virtual DbSet<Stock_Items_import> Stock_Items_import { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<Users_import> Users_import { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categories>()
                .HasMany(e => e.Products_import)
                .WithRequired(e => e.Categories)
                .HasForeignKey(e => e.Категория)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Manufacter>()
                .HasMany(e => e.Products_import)
                .WithRequired(e => e.Manufacter)
                .HasForeignKey(e => e.Производство)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Orders_import>()
                .HasMany(e => e.Order_Items)
                .WithRequired(e => e.Orders_import)
                .HasForeignKey(e => e.Заказ)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Products_import>()
                .HasMany(e => e.Order_Items)
                .WithRequired(e => e.Products_import)
                .HasForeignKey(e => e.Товар)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Products_import>()
                .HasMany(e => e.Stock_Items_import)
                .WithRequired(e => e.Products_import)
                .HasForeignKey(e => e.Наименование_товара)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Purpose>()
                .HasMany(e => e.Products_import)
                .WithRequired(e => e.Purpose)
                .HasForeignKey(e => e.Назначение)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Roles>()
                .HasMany(e => e.Users_import)
                .WithRequired(e => e.Roles)
                .HasForeignKey(e => e.Роль)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sizes_import>()
                .HasMany(e => e.Order_Items)
                .WithRequired(e => e.Sizes_import)
                .HasForeignKey(e => e.Размер_рамы)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sizes_import>()
                .HasMany(e => e.Stock_Items_import)
                .WithRequired(e => e.Sizes_import)
                .HasForeignKey(e => e.Размер_рамы)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users_import>()
                .HasMany(e => e.Orders_import)
                .WithRequired(e => e.Users_import)
                .HasForeignKey(e => e.Пользователь)
                .WillCascadeOnDelete(false);
        }
    }
}
