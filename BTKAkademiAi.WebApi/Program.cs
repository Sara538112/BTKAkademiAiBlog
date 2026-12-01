using BTKAkademiAi.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services
    .AddSwaggerServices()
    .AddMappingServices()
    .AddDatabaseServices(builder.Configuration)
    .AddIdentityServices();

var app = builder.Build();

app.UseSwaggerPipeline();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();