using unidad3actividadv2.Models.Entities;
using unidad3actividadv2.Repositories;
using unidad3actividadv2.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();

//Registros
builder.Services.AddDbContext<AnimalesContext>();
builder.Services.AddScoped<ClaseService>();
builder.Services.AddScoped<EspeciesService>();
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));


//nunca registres un registro después de build
var app = builder.Build();

//app.UseRouting();


app.MapControllerRoute(
      name: "areas",
      pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );
app.MapAreaControllerRoute(
    name: "default",
    areaName: "Usuario",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );

//app.MapDefaultControllerRoute();

app.UseStaticFiles();

app.Run();
