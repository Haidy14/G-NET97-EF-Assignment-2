using Assignment_EntityFramework.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Assignment_EntityFramework
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using EventHubDbContext dbContext =
                new EventHubDbContext();

            await dbContext.Database.MigrateAsync();
        }
    }
}