using backend.Data;

var builder = WebApplication.CreateBuilder(args);

// Liga o banco de dados
DatabaseSetup setup = new DatabaseSetup();
setup.InicializarBancoDeDados();

// Configurar o CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact", policy =>
    {
        policy.AllowAnyOrigin()   // Permite qualquer origem
              .AllowAnyHeader()   // Permite qualquer tipo de cabeçalho
              .AllowAnyMethod();  // Permite GET, POST, DELETE ...
    });
});

// Serviços padrões da API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Aplicando o CORS
app.UseCors("PermitirReact");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();