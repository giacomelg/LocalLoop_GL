using LocalLoop.Web.DataServices;

var builder = WebApplication.CreateBuilder(args);

// --- Couche presentation : les pages Razor (.cshtml / .cshtml.cs) ---
builder.Services.AddRazorPages();

// --- Couche API : les controleurs appeles par les APIClient_*.js ---
builder.Services.AddControllers();

// --- Couche acces aux donnees : un Repository par entite ---
builder.Services.AddScoped<ObjetRepository>();
builder.Services.AddScoped<UserRepository>();

// --- Documentation Swagger, utile pour tester les endpoints ---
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
app.UseAuthorization();

app.MapRazorPages();   // -> /Objets
app.MapControllers();  // -> /api/objets

app.Run();
