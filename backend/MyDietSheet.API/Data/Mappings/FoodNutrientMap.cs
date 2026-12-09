using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace MyDietSheet.API.Data.Mappings
{
    public class FoodNutrientMap : IEntityTypeConfiguration<FoodNutrient>
    {
        public void Configure(EntityTypeBuilder<FoodNutrient> builder)
        {
            builder.ToTable("FoodNutrients");

            builder.HasKey(fn => new { fn.FoodId, fn.NutrientId });
        }
    }
}
