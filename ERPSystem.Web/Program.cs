using ERPSystem.Application.Abstractions;
using ERPSystem.Identity;
using ERPSystem.Identity.Seed;
using ERPSystem.Infrastructure;
using ERPSystem.Modules.HRM.Presentation;
using ERPSystem.Persistence;
using ERPSystem.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Shared Idenity
builder.Services.AddCustomIdentity(builder.Configuration);

//Master Db Module Registry
builder.Services.AddDbContext<MasterDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("ErpSystemMasterConn")));

builder.Services.AddScoped<IModuleRegistry, ModuleRegistry>();
builder.Services.AddScoped<IModule, HRMModule>();
new ERPSystem.Modules.HRM.Presentation.HRMModule().RegisterServices(builder.Services, builder.Configuration);
// AddScoped<IModule, HRMModule>() etc. go here once each module Presentation project exists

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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
using(var scope = app.Services.CreateScope())
{
    var identityDb = scope.ServiceProvider.GetRequiredService<ERPSystem.Identity.Data.AppIdentityDbContext>();
    await identityDb.Database.MigrateAsync();
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);

    var masterDb = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    await masterDb.Database.MigrateAsync();
    await ModuleSeeder.SeedAsync(masterDb);
}

app.Run();
