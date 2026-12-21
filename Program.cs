using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using NykantStatic;
using NykantStatic.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ColorService>();
builder.Services.AddScoped<ProductLengthService>();

await builder.Build().RunAsync();
