using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyTakeProject.DataContext.MSSQL;
using MyTakeProject.EntityModels.Sql.Models;

namespace MyTakeProject.EntityModels;
/// <summary>
/// Adds Context to the specified IService Collection. Uses the MSSQL database provider
/// </summary>
/// <param name="services">The service collection to add the context to</param>
/// <param name="relativePath">The relative path to the database file from the output directory</param>
/// <param name="databaseName">The name of the database file</param>
/// <returns>The updated service collection. This can be used to add more services</returns>
    public static class MyTakeProjectContextExtensions
    {
        public static IServiceCollection AddMyTakeProjectContext(this IServiceCollection services, // The type to extend
        string relativePath ="..",
        string databaseName = "master.db")
        {
            string path = Path.Combine(relativePath, databaseName);
            path = Path.GetFullPath(path);
            MyTakeProjectContextLogger.WriteLine($"Database path: {path}");
            if(!File.Exists(path))
            {
                throw new FileNotFoundException($"message : {path} not found, filename: path");
            }
            services.AddDbContext<MasterContext>(options =>
            {
                options.UseSqlServer($"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={path};Integrated Security=True;Connect Timeout=30")
                .LogTo(MyTakeProjectContextLogger.WriteLine, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuting]);
            
        }//Register with a transient lifetime to avoid concurrency issues in Blazor server-side projects.
        ,contextLifetime: ServiceLifetime.Transient,
        optionsLifetime: ServiceLifetime.Transient);
            return services;
        }
    }