using backend.database;
using backend.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using backend.application;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<CadastroService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDBContext>(options =>
        options.UseMySql(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
        )
    );
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false, 
            ValidateAudience = false, 
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )
        };
    });

var app = builder.Build();
app.UseRouting();
app.UseCors();
app.MapOpenApi();
app.MapControllers();
app.UseHttpsRedirection();

app.MapGet("/api/categorias", () => 
    Enum.GetValues<CategoriaEnum>()
        .Select(e => new { Id = (int)e, Nome = e.ToString() }));
app.MapGet("/api/produtosDesc/{id:int}", async (int id, ApplicationDBContext db) =>
    await db.produtos.FindAsync(id) is Produto p 
        ? Results.Ok(p) 
        : Results.NotFound()).RequireAuthorization();

app.MapGet("/api/produtos/{id}", async (int id, ApplicationDBContext db) =>
    await db.produtos.FindAsync(id) is Produto p ? Results.Ok(p) : Results.NotFound()).RequireAuthorization();

app.MapPost("/api/pedidos", async (PedidoRequest request, ApplicationDBContext db) =>
{
    var produtosNoBanco = await db.produtos
        .Where(p => request.ProdutoIds.Contains(p.Id))
        .ToListAsync();

    if (!produtosNoBanco.Any()) return Results.BadRequest("Nenhum produto válido.");

    decimal totalGeral = produtosNoBanco.Sum(p => p.Preco);

    var novoPedido = new Pedido
    {
        UsuarioId = request.UsuarioId,
        ValorTotal = totalGeral,
    };

    db.pedidos.Add(novoPedido);
    await db.SaveChangesAsync();

    return Results.Created($"/api/pedidos/{novoPedido.Id}", novoPedido);
}).RequireAuthorization();

app.MapGet("/api/produtos-lista", async (ApplicationDBContext db)=> await db.produtos.ToListAsync());


app.UseAuthentication(); 
app.UseAuthorization(); 

app.MapOpenApi();
app.UseHttpsRedirection();

app.Run();

record PedidoRequest(List<int> ProdutoIds, int UsuarioId);
