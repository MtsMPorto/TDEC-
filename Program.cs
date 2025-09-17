var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
List<Tarefa> tarefas = new List<Tarefa>();
int proximoId = 0;
// /tarefas - retorna todas as tarefas
app.MapGet("/tarefas", () =>
{
    return Results.Ok(tarefas);
});
// /tarefas/id - busca tarefa pelo id

app.MapGet("/tarefas/{id:int}", (int id) =>
{
    Tarefa TarefaEncontrada = null;

    for (int i = 0; i < tarefas.Count; i++)
    {
        if (tarefas[i].Id == id)
            TarefaEncontrada = tarefas[i];
    }
    if (TarefaEncontrada != null)
    {
        return Results.Ok(TarefaEncontrada);
    }
    else
    {
        return Results.NotFound($"Tarefa com Id{id} não encontarda.");
    }
});
// /tarefas - criar nova tarefa
app.MapPost("/tarefas", (Tarefa novaTarefa) =>
{
    if (string.IsNullOrWhiteSpace(novaTarefa.Titulo))
        return Results.BadRequest("O título é obrigatório");
    novaTarefa.Id = proximoId++;
    novaTarefa.DataDeCriacao = DateTime.Now;
    novaTarefa.Concluida = false;

    tarefas.Add(novaTarefa);
    return Results.Created($"/tarefa/{novaTarefa.Id}", novaTarefa);
});
// /tarefas/id - excluir a tarefa
app.MapDelete("/tarefas/{id;int}", (int id) =>
{
    var TarefaEncontrada = tarefas.FirstOrDefault(t => t.Id == id);
    if (TarefaEncontrada == null)
        return Results.NotFound($"Tarefa com o Id{id} não existe.");
    tarefas.Remove(TarefaEncontrada);
    return Results.NoContent();
});


// /tarefas/id - atualiza a tarefa
app.MapPut("/tarefas/{id:int}", (int id, Tarefa tarefaatualizada) =>
{
    var TarefaEncontrada = tarefas.FirstOrDefault(t => t.Id == id);
    if (TarefaEncontrada == null)
        return Results.NotFound($"Tarefa com o Id{id} não existe.");
    if (string.IsNullOrWhiteSpace(tarefaatualizada.Titulo))
        return Results.BadRequest("O título é obrigatório");
    TarefaEncontrada.Titulo = tarefaatualizada.Titulo;
    TarefaEncontrada.Descricao = tarefaatualizada.Descricao;
    TarefaEncontrada.Concluida = tarefaatualizada.Concluida;
    return Results.Ok(TarefaEncontrada);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();