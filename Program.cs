using ApiNETSchool.Models;
using ApiNETSchool.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1) Registrar los servicios en el contenedor 
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddScoped<IProfesorService, ProfesorService>();
builder.Services.AddScoped<INotumService, NotumService>();


builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(op => {
    op.AddPolicy("notasApp", builder =>
    {
        builder.WithOrigins("http://localhost:4200")
        .SetIsOriginAllowedToAllowWildcardSubdomains()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

//Agregamos la cadena de conexion a nuestras clases de servicio en donde
//incluimos el contexto de datos que contiene la información de la base de datos
builder.Services.AddDbContext<ApiSchoolDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("conexion"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiNETSchool v1");
    });
}

app.UseCors("notasApp");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
