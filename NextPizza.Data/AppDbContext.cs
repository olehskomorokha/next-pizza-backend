using Microsoft.EntityFrameworkCore;
using NextPizza.Data.Models;

namespace NextPizza.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    DbSet<Pizza> Pizzas { get; set; }
    DbSet<User> Users { get; set; }
    DbSet<Order> Orders { get; set; }
    DbSet<OrderDetailIngredient> OrderDetailIngredients { get; set; }
    DbSet<OrderDetail> OrderDetails { get; set; }
    DbSet<Ingredient> Ingredients { get; set; }
    DbSet<PizzaIngredient> PizzaIngredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<OrderDetail>().Property(p => p.UnitPrice).HasColumnType("decimal(18,2)");
    }
}