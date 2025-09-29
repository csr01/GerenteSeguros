using ContratacaoService.Application.UseCases;
using ContratacaoService.Infrastructure.Repositories;
using Microsoft.Extensions.Options;
using Shared.DbConnection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IDbConnectionFactory>(sp =>
    new SqlConnectionFactory(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IContratarPropostaUseCase, ContratarPropostaUseCase>();

builder.Services.AddScoped<IContratacaoRepository, ContratacaoRepository>();

builder.Services.AddHttpClient("PropostaService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PropostaServiceUrl"]);
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Proposta API",
        Version = "v1",

    });

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
