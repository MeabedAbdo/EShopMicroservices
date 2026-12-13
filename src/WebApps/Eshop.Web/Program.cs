


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

string EshopGatewayUrl = builder.Configuration["AppSettings:ApiGatewayUrl"] ?? throw new InvalidOperationException("ApiGatewayUrl is not configured.");
// Program.cs
ReflectionSupport.EnsureRegistered();
builder.Services.AddRefitGeneratedClient<ICatalogService>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(EshopGatewayUrl);
    });
builder.Services.AddRefitGeneratedClient<IBasketService>().
    ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(EshopGatewayUrl);
    });
builder.Services.AddRefitGeneratedClient<IOrderingService>().
    ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(EshopGatewayUrl);
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
