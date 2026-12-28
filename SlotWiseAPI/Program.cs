using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SlotWiseAPI.Data;
using SlotWiseAPI.Models;
using SlotWiseAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<PasswordHasher<UserItem>>();
builder.Services.AddScoped<IResourceCategoryService,ResourceCategoryService>();
builder.Services.AddScoped<IResourceService,ResourceService>();
builder.Services.AddScoped<IResourceAvailService,ResourceAvailService>();
//register the db context
builder.Services.AddDbContext<ApplicationContext>(options=>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DEVConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
