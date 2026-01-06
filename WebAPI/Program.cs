using Microsoft.EntityFrameworkCore;
using Persistence;
using AutoMapper;
using Application.vendor;
using Application.Core;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultDbConnection"),
        sql => sql.MigrationsAssembly("Persistence")
    )
);

// ✅ MediatR v12 registration (CORRECT)
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<VendorMasterCreate>();
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(VendorMappingProfile).Assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
