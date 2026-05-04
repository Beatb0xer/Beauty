using Microsoft.EntityFrameworkCore;
using Beauty.Data;

namespace Beauty.Services
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync()
        {
            try
            {
                using var context = new BeautyContext();

                // Ensure the database is created
                await context.Database.EnsureCreatedAsync();

                // Apply migrations if any
                try
                {
                    await context.Database.MigrateAsync();
                }
                catch
                {
                    // Migrations might not exist for SQLite, that's okay
                }

                // Seed initial data if empty
                if (!await context.Services.AnyAsync())
                {
                    await SeedInitialDataAsync(context);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                throw;
            }
        }

        private static async Task SeedInitialDataAsync(BeautyContext context)
        {
            // Add default services
            var services = new[]
            {
                new Models.Service 
                { 
                    Name = "Стрижка", 
                    Description = "Классическая стрижка волос",
                    Price = 500,
                    DurationMinutes = 30,
                    Category = "Волосы"
                },
                new Models.Service 
                { 
                    Name = "Окрашивание", 
                    Description = "Окрашивание волос",
                    Price = 1500,
                    DurationMinutes = 90,
                    Category = "Волосы"
                },
                new Models.Service 
                { 
                    Name = "Маникюр", 
                    Description = "Уход за ногтями и маникюр",
                    Price = 600,
                    DurationMinutes = 60,
                    Category = "Ногти"
                },
                new Models.Service 
                { 
                    Name = "Педикюр", 
                    Description = "Уход за ногтями ног",
                    Price = 800,
                    DurationMinutes = 60,
                    Category = "Ногти"
                },
                new Models.Service 
                { 
                    Name = "Укладка волос", 
                    Description = "Профессиональная укладка",
                    Price = 400,
                    DurationMinutes = 45,
                    Category = "Волосы"
                }
            };

            context.Services.AddRange(services);
            await context.SaveChangesAsync();
        }
    }
}
