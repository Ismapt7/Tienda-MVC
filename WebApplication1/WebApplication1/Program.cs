using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddMvcOptions(options =>
    {
        options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(
            nombre => $"El campo {nombre} es obligatorio.");
        options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(
            nombre => $"El campo {nombre} es obligatorio.");
        options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
            (valor, nombre) => $"El valor '{valor}' no es válido para {nombre}.");
        options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(
            valor => $"El valor '{valor}' no es válido.");
    });

// Conexión con SQL Server
builder.Services.AddDbContext<TiendaContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Tienda")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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

app.Run();