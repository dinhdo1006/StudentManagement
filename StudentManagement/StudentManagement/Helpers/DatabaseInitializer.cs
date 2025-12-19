using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;

namespace StudentManagement.Helpers;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        try
        {
            await context.Database.EnsureCreatedAsync();
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                await context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }
}
