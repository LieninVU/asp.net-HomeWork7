using HomeWork7.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register the RandomNumberService as a transient service
builder.Services.AddTransient<RandomNumberService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Add endpoints for home page and test page
app.MapGet("/", (RandomNumberService randomNumberService) =>
    $"Home Page - Generated Random Number: {randomNumberService.Number}");

app.MapGet("/test", (RandomNumberService randomNumberService) =>
    $"Test Page - Generated Random Number: {randomNumberService.Number}");

app.Run();
