using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Messages de liaison de formulaire en français (anglais par défaut).
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Ce champ est obligatoire.");
    messages.SetValueIsInvalidAccessor(_ => "La valeur saisie n'est pas valide.");
    messages.SetAttemptedValueIsInvalidAccessor((_, _) => "La valeur saisie n'est pas valide.");
    messages.SetValueMustBeANumberAccessor(_ => "Saisissez un nombre.");
});
builder.Services.AddDbContext<VetCareDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VetCareDb")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");

// Dates en français. Le séparateur décimal reste le point, car c'est ce que les
// navigateurs envoient pour <input type="number"> ("12.50") : avec la virgule
// de fr-FR, la clôture d'une consultation à 12.50 serait refusée.
var culture = (CultureInfo)CultureInfo.GetCultureInfo("fr-FR").Clone();
culture.NumberFormat.NumberDecimalSeparator = ".";
var localisation = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture)
};
localisation.RequestCultureProviders.Clear();
app.UseRequestLocalization(localisation);

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VetCareDbContext>();
    await DbInitializer.InitializeAsync(db);
}

app.Run();
