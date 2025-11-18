using Microsoft.EntityFrameworkCore;

public static class MigrationExtensions
{
    public static void ApplyMigrationsWithRetry<T>(this IServiceProvider services, int retryCount = 10)
        where T : DbContext
    {
        int retries = retryCount;

        while (retries > 0)
        {
            try
            {
                using var scope = services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<T>();

                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }

                return; // success
            }
            catch (Exception ex)
            {
                retries--;
                Console.WriteLine($"Migration failed. Retries left: {retries}. Error: {ex.Message}");
                Thread.Sleep(3000);
            }
        }

        throw new Exception("Migration failed after multiple retries.");
    }
}
