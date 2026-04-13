ï»¿using TestClone1.DatabaseContext;

namespace TestClone1.Seed
{
    public partial class DataSeeder
    {
        public static void Seed(
            ApplicationDbContext context)
        {
            SeedTenants(context);
        }
    }
}
