using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using dms.Persistence.Repositories;
using dms.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace dms.Persistence
{
    public static class PersistenceServicesRegister
    {
        public static IServiceCollection AddPersistenceServicesRegister(
            this IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer("name=Document_Management_System"));

            services.AddScoped(typeof(IRepository<>), typeof(EFRepository<>));
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IDocumentShareRepository, DocumentShareRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWorkEFCore>();
            return services;
        }
    }
}
