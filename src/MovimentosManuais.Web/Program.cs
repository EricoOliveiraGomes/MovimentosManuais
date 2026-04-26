using System.Globalization;
using Microsoft.AspNetCore.Localization;
using MovimentosManuais.Application.Contracts;
using MovimentosManuais.Application.Services;
using MovimentosManuais.Domain.Repositories;
using MovimentosManuais.Domain.Services;
using MovimentosManuais.Infrastructure.Data;
using MovimentosManuais.Infrastructure.Repositories;
using MovimentosManuais.Web.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("MovimentosManuais")
    ?? throw new InvalidOperationException("A connection string 'MovimentosManuais' não foi configurada.");

builder.Services.Configure<ManualMovementUiOptions>(
    builder.Configuration.GetSection(ManualMovementUiOptions.SectionName));

builder.Services.AddSingleton<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductCosifRepository, ProductCosifRepository>();
builder.Services.AddScoped<IManualMovementRepository, ManualMovementRepository>();
builder.Services.AddScoped<IManualMovementDomainService, ManualMovementDomainService>();
builder.Services.AddScoped<IManualMovementAppService, ManualMovementAppService>();

var supportedCultures = new[] { new CultureInfo("pt-BR") };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("pt-BR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/MovimentosManuais/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRequestLocalization();
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=MovimentosManuais}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
