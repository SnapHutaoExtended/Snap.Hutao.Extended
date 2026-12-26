// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Snap.Hutao.Remastered.Core.Database;
using Snap.Hutao.Remastered.Core.Text.Json;
using Snap.Hutao.Remastered.Model.Entity.Database;

namespace Snap.Hutao.Remastered.Core.DependencyInjection;

public static partial class ServiceCollectionExtension
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static partial IServiceCollection AddServices(this IServiceCollection services);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddJsonOptions()
        {
            return services.AddSingleton(JsonOptions.Default);
        }

        public IServiceCollection AddDatabase()
        {
            return services.AddDbContextPool<AppDbContext>(AddDbContext);

            static void AddDbContext(IServiceProvider serviceProvider, DbContextOptionsBuilder builder)
            {
                string dbFile = HutaoRuntime.GetDataDirectoryFile(DatabaseSchema.UserDatabaseFileName);
                // Only DatabaseStartup can create a database. An unavailable drive or a
                // removed file must never turn into an empty user profile.
                string sqlConnectionString = new SqliteConnectionStringBuilder
                {
                    DataSource = dbFile,
                    Mode = SqliteOpenMode.ReadWrite,
                }.ToString();

                builder
#if DEBUG
                    .EnableSensitiveDataLogging()
#endif
                    .AddInterceptors(SentryDbCommandInterceptor.Instance)
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                    .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
                    .UseSqlite(sqlConnectionString);
            }
        }
    }
}
