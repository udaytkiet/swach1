using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using swach1;
using swach1.Application.Commands;
using swach1.Application.Queries;
using swach1.Core.Interfaces;
using swach1.Infrastructure.Data;
using swach1.Infrastructure.Data.Repositories;
using swach1.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4209") // your Angular URL
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddAppDI();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Register MediatR with handlers from the Application assembly
builder.Services.AddMediatR(cfg =>
     cfg.RegisterServicesFromAssemblies(
         typeof(GetAllSocietyMasterQuery).Assembly,
         typeof(GetAllSocietyMasterQueryHandler).Assembly,
         typeof(GetSocietyMasterByIdQuery).Assembly,
         typeof(GetSocietyMasterByIdQueryHandler).Assembly,
         typeof(AddSocietyMasterCommand).Assembly,
         typeof(AddSocietyMasterCommandHandler).Assembly,
         typeof(UpdateSocietyMasterCommand).Assembly,
         typeof(UpdateSocietyMasterCommandHandler).Assembly,
         typeof(DeleteSocietyMasterCommand).Assembly,
         typeof(DeleteSocietyMasterCommandHandler).Assembly)         
     );
builder.Services.AddMediatR(cfg =>
     cfg.RegisterServicesFromAssemblies(
           typeof(GetAllProductMasterQuery).Assembly,
         typeof(GetAllProductMasterQueryHandler).Assembly,
         typeof(GetProductMasterByIdQuery).Assembly,
         typeof(GetProductMasterByIdQueryHandler).Assembly,
         typeof(AddProductMasterCommand).Assembly,
         typeof(AddProductMasterCommandHandler).Assembly,
         typeof(UpdateProductMasterCommand).Assembly,
         typeof(UpdateProductMasterCommandHandler).Assembly,
         typeof(DeleteProductMasterCommand).Assembly,
         typeof(DeleteProductMasterCommandHandler).Assembly)
     );

builder.Services.AddMediatR(cfg =>
     cfg.RegisterServicesFromAssemblies(
           typeof(GetAllMappingQuery).Assembly,
         typeof(GetAllMappingQueryHandler).Assembly,
         typeof(GetMappingByIdQuery).Assembly,
         typeof(GetMappingByIdQueryHandler).Assembly,
         typeof(AddMappingCommand).Assembly,
         typeof(AddMappingCommandHandler).Assembly,
         typeof(UpdateMappingCommand).Assembly,
         typeof(UpdateMappingCommandHandler).Assembly,
         typeof(DeleteMappingCommand).Assembly,
         typeof(DeleteMappingCommandHandler).Assembly)
     );

// 3. Register your repository
builder.Services.AddScoped<ISocietyMasterRepository, SocietyRepository>();
builder.Services.AddScoped<IProductMasterRepository, ProductRepository>();
builder.Services.AddScoped<IMappingRepository, MappingRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAngularApp");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
