
using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Mapping;
using BTKAkademiAi.WebApi.Dtos.RegisterDtos;
using Microsoft.AspNetCore.Identity;
using BTKAkademiAi.WebApi.Models;
using Microsoft.AspNetCore.Authentication.Cookies;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<GeneralMapping>());

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<BlogAiContext>()
    .AddDefaultTokenProviders();

builder.Services.AddDbContext<BlogAiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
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
