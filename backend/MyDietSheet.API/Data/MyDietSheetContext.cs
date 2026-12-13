using Microsoft.EntityFrameworkCore;
using MyDietSheet.API.Models;

namespace MyDietSheet.API.Data;

public class MyDietSheetContext : DbContext
{
    public MyDietSheetContext(DbContextOptions<MyDietSheetContext> options) : base(options)
    {
    }

    public DbSet<Food> Foods => Set<Food>();
    public DbSet<FoodNutrient> FoodNutrients => Set<FoodNutrient>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<MealItem> Items => Set<MealItem>();
    public DbSet<Nutrient> Nutrients => Set<Nutrient>();
    public DbSet<Planning> Plannings => Set<Planning>();
    public DbSet<Week> Weeks => Set<Week>();
    public DbSet<User> Users => Set<User>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfigurationsFromAssembly(
            typeof(MyDietSheetContext
            ).Assembly);
    }
}
