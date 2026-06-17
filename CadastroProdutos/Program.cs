using CadastroProdutos.Data;
using CadastroProdutos.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Adicionando Endpoints depois de instalar o Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Produto") ?? "Data Source = ProdutoM.db";

builder.Services.AddSqlite<AppDbContext>(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Adicionando a configuração Swagger para uma melhor visualização no navegador
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoint para listar todos os produtos
app.MapGet("/produtos", (AppDbContext db) =>
{
    return db.ProdutoM;
});

// Endpoint para buscar produtos por id
app.MapGet("/produtos/{id}", (AppDbContext db, int id) =>
{
    var prod = db.ProdutoM.FirstOrDefault(x => x.Id == id);

    return prod is not null
    ? Results.Ok(prod)
    : Results.NotFound($"Produto com o Id {id} não encontrado!");
});

// Endpoint para criar um novo produto
app.MapPost("/produtos", (Produto novoProd, AppDbContext db) =>
{
    db.ProdutoM.Add(novoProd);

    db.SaveChanges();

    return Results.Ok("Produto criado com sucesso!");
});

// Endpoint para atualizar um produto
app.MapPut("/produtos/{id}", (int id, Produto prodAtualizado, AppDbContext db) =>
{
    var prod = db.ProdutoM.FirstOrDefault(x => x.Id == id);

    if (prod is null)
    {
        return Results.NotFound($"Produto com Id {id} não encontrado!");
    }

    prod.Id = prodAtualizado.Id;
    prod.Nome = prodAtualizado.Nome;
    prod.Valor = prodAtualizado.Valor;
    prod.Estoque = prodAtualizado.Estoque;

    db.SaveChanges();

    return Results.Ok(prod);
});

// Endpoint para deletar um produto
app.MapDelete("/produtos/{id}", (int id, AppDbContext db) =>
{
    var prod = db.ProdutoM.FirstOrDefault(x => x.Id == id);

    if (prod is null)
    {
        return Results.NotFound($"Produto com Id {id} não encontrado!");
    }

    db.ProdutoM.Remove(prod);

    db.SaveChanges();

    return Results.Ok("Produto excluido com sucesso!");
});

app.Run();