using TodoList.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TarefaService>();
builder.Services.AddControllers();
builder.Services.AddCors(p => p.AddDefaultPolicy(opt =>
    opt.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseCors();
app.MapControllers();
app.Run();
