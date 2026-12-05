using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using RechKeeper.Aplicacao;
using RechKeeper.Infraestrutura;
using RechKeeper.Infraestrutura.Orm;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddCamadaAplicacao();
builder.Services.AddCamadaInfraestrutura(builder.Configuration);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using IServiceScope scope = app.Services.CreateScope();

    RechKeeperDbContext dbContext = scope.ServiceProvider.GetRequiredService<RechKeeperDbContext>();

    dbContext.Database.Migrate();
}
else
{
    app.UseExceptionHandler("/erro");
    app.UseHsts();
}

CultureInfo culturaPtBr = new("pt-BR");

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaPtBr),
    SupportedCultures = [culturaPtBr],
    SupportedUICultures = [culturaPtBr]
});

// Respostas de erro sem corpo (404, 400, 405...) são re-executadas na página amigável de erro.
app.UseStatusCodePagesWithReExecute("/erro/{0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
