using Catalog.Application;
using Catalog.Application.DataContract;
using Catalog.Application.DataContract.Product;
using Catalog.Application.DataContract.ProductCategory;
using Catalog.Application.Product;
using Catalog.Application.ProductCategory;
using Catalog.Domain.Product;
using Catalog.Domain.ProductCategory;
using Catalog.Persistence.EF;
using Catalog.Persistence.EF.Repository;
using Framework.Core;
using Microsoft.EntityFrameworkCore;
using MassTransit;
using Framework.Bus.MassTransit;
using Catalog.Domain.Contract;
using Framework.Core.Bus;
using Framework.Core.Domain;
using Framework.Persistence.EF;
using OrderManagement.Persistence;
using Bus = Framework.Core.Bus.Bus;

namespace Catalog.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //TODO Implement Auto register command handlers
            builder.Services.AddScoped<ICommandHandler<CreateProductCommand>, CreateProductCommandHandler>();
            builder.Services.AddScoped<ICommandHandler<CreateProductCategoryCommand>, ProductCategoryCommandHandler>();
            builder.Services.AddScoped<ICommandBus, Bus>();
            builder.Services.AddScoped<IEventBus, MasstransitBus>();
            builder.Services.AddScoped<IProductRepository, ProductAggregateRepository>();
            builder.Services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            builder.Services.AddDbContext<OrderManagementDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "OrderManagement"));
            });
                ;
            builder.Services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host("localhost", "ea", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });
                });
            });

            //  builder.Services.AddMassTransitHostedService();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}