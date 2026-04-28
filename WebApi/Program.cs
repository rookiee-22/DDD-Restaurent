//using Infrastructure;
//using Microsoft.EntityFrameworkCore;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(connectionString));

//var app = builder.Build();
//app.UseSwagger();
//app.UseSwaggerUI();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
using Application.Applications.Admins;
using Application.Applications.Bills;
using Application.Applications.CartItems;
using Application.Applications.Carts;
using Application.Applications.Categories;
using Application.Applications.Orders;
using Application.Applications.Products;
using Application.Applications.Tables;
using Application.Common;
using Application.Services;
using AutoMapper;
using Infrastructure;
using Infrastructure.Repositories.Admins;
using Infrastructure.Repositories.Bills;
using Infrastructure.Repositories.CartItems;
using Infrastructure.Repositories.Carts;
using Infrastructure.Repositories.Categories;
using Infrastructure.Repositories.Orders;
using Infrastructure.Repositories.Products;
using Infrastructure.Repositories.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
//builder.Services.AddAutoMapper(typeof(Mapping));
builder.Services.AddTransient<ICategoryApplication, CategoryApplication>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IProductApplication, ProductApplication>();
builder.Services.AddTransient<IBillApplication,BillApplication>();
builder.Services.AddTransient<IBillRepository, BillRepository>();
builder.Services.AddTransient<IAdminApplication,AdminApplication>();
builder.Services.AddTransient<IAdminRepository,AdminRepository>();
builder.Services.AddTransient<ICartItemApplication,CartItemApplication>();
builder.Services.AddTransient<ICartItemRepository,CartItemRepository>();
builder.Services.AddTransient<ICartApplication,CartApplication>();
builder.Services.AddTransient<ICartRepository,CartRepository>();
builder.Services.AddTransient<IOrderApplication,OrderApplication>();
builder.Services.AddTransient<IOrderRepository,OrderRepository>();
builder.Services.AddTransient<ITableApplication,TableApplication>();
builder.Services.AddTransient<ITableRepository,TableRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
// For Validate Token
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]))
        };
    });


// For take token in header in swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter JWT Token"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(typeof(Mapping));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();