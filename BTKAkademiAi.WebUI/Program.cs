using BTKAkademiAi.WebUI.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient();
builder.Services.AddScoped<BTKAkademiAi.WebUI.Services.IAiEmailReplyService, BTKAkademiAi.WebUI.Services.AiEmailReplyService>();
builder.Services.AddScoped<BTKAkademiAi.WebUI.Services.IMailSender, BTKAkademiAi.WebUI.Services.SmtpMailSender>();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]);
});
builder.Services.AddHttpClient();
builder.Services.AddScoped<OpenAiService>();
builder.Services.AddSignalR();
builder.Services.AddHttpClient();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Default}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
    
app.MapHub<BTKAkademiAi.WebUI.Hubs.ChatHub>("/chathub");

app.Run();
