using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Biblioteca_cp4.Models;
using Biblioteca_cp4.Service;
using Biblioteca.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Biblioteca API",
        Version = "v1",
        Description = "API ASP.NET Core MVC para gerenciar livros e autores (Checkpoint 004)"
    });
});

// ===== CONFIGURAÇÃO DO MONGODB =====

// Lê as configurações de conexão do appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// Registra o cliente MongoDB como singleton
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var config = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    return new MongoClient(config.ConnectionString);
});

// Registra a coleção de livros como singleton
builder.Services.AddSingleton<IMongoCollection<Book>>(sp =>
{
    var config = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    var client = sp.GetRequiredService<IMongoClient>();
    var database = client.GetDatabase(config.DatabaseName);
    return database.GetCollection<Book>(config.BooksCollectionName);
});

// Registra o serviço de livros
builder.Services.AddScoped<BookService>();

// ===== FIM CONFIG MONGODB =====

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca API v1");
        c.RoutePrefix = string.Empty; // Swagger abre direto na raiz
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// MVC default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API routes
app.MapControllers();

app.Run();