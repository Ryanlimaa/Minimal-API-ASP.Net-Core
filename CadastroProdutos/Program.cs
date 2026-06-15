using CadastroProdutos.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Adicionando Endpoints depois de instalar o Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

var produtos = new List<Produto>()
{
    new Produto() {Id = 1, Nome = "Notebook", Valor = 2500.00, Estoque = 10},
    new Produto() {Id = 2, Nome = "Mouse", Valor = 100, Estoque = 20}
};

// Endpoint para listar todos os produtos
app.MapGet("/produtos", () =>
{
    return produtos;
});

// Endpoint para buscar produtos por id
app.MapGet("/produtos/{id}", (int id) =>
{
    var prod = produtos.FirstOrDefault(x => x.Id == id);

    return prod is not null
    ? Results.Ok(prod)
    : Results.NotFound($"Produto com o Id {id} não encontrado!");
});

// Endpoint para criar um novo produto
app.MapPost("/produtos", (Produto novoProd) =>
{
    produtos.Add(novoProd);
    return Results.Ok("Produto criado com sucesso!");
});

// Endpoint para atualizar um produto
app.MapPut("/produtos/{id}", (int id, Produto prodAtualizado) =>
{
    var prod = produtos.FirstOrDefault(x => x.Id == id);

    if (prod is null)
    {
        return Results.NotFound($"Produto com Id {id} não encontrado!");
    }

    prod.Id = prodAtualizado.Id;
    prod.Nome = prodAtualizado.Nome;
    prod.Valor = prodAtualizado.Valor;
    prod.Estoque = prodAtualizado.Estoque;

    return Results.Ok(prod);
});

// Endpoint para deletar um produto
app.MapDelete("/produtos/{id}", (int id) =>
{
    var prod = produtos.FirstOrDefault(x => x.Id == id);

    if (prod is null)
    {
        return Results.NotFound($"Produto com Id {id} não encontrado!");
    }

    produtos.Remove(prod);

    return Results.Ok("Produto excluido com sucesso!");
});

app.Run();