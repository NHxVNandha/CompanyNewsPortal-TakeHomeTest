using CompanyNewsPortal.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// ===== Tambahkan CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // React dev server
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Tambahkan services lain
builder.Services.AddControllers();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddControllersWithViews();

// ===== Umbraco setup =====
builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddDeliveryApi()
    .AddComposers()
    .Build();

WebApplication app = builder.Build();

// Boot Umbraco
await app.BootUmbracoAsync();

// Redirect root to /news
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/news");
        return;
    }
    await next();
});

// ===== Gunakan CORS =====
app.UseCors("AllowReact");

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseInstallerEndpoints();
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

// Map API controllers
app.MapControllers();

await app.RunAsync();
