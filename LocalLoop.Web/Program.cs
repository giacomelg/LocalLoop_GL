using System.Globalization;
using System.Text.Json.Serialization;
using LocalLoop.Web.Repositories;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authentication.Cookies;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllers(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/compte/connexion";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else
                context.Response.Redirect(context.RedirectUri);

            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
builder.Services.AddScoped<ICategorieRepository, CategorieRepository>();
builder.Services.AddScoped<IObjetRepository, ObjetRepository>();
builder.Services.AddScoped<IPanierRepository, PanierRepository>();
builder.Services.AddScoped<ICommandeRepository, CommandeRepository>();
builder.Services.AddScoped<IEvaluationRepository, EvaluationRepository>();
builder.Services.AddScoped<IEvaluationProprietaireRepository, EvaluationProprietaireRepository>();
builder.Services.AddScoped<ISignalementRepository, SignalementRepository>();

builder.Services.AddScoped<UtilisateurService>();
builder.Services.AddScoped<CategorieService>();
builder.Services.AddScoped<ObjetService>();
builder.Services.AddScoped<PanierService>();
builder.Services.AddScoped<CommandeService>();
builder.Services.AddScoped<EvaluationService>();
builder.Services.AddScoped<EvaluationProprietaireService>();
builder.Services.AddScoped<SignalementService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ConnectionService>();
builder.Services.AddScoped<PhotoService>();
builder.Services.AddScoped<MailService>();
builder.Services.AddHttpClient<PaypalService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.Run();
