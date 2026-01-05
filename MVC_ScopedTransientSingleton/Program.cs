using MVC_ScopedTransientSingleton.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Singleton
builder.Services.AddSingleton<ISingletonService, OperationService>();
//Transient
builder.Services.AddTransient<ITransientService, OperationService>();
//Scoped
builder.Services.AddScoped<IScopedService, OperationService>();

var app = builder.Build();



app.UseRouting();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
