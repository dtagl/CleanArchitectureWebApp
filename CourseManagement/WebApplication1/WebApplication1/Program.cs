using System.Data;
using Application.Services;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Swagger/OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Register Npgsql connection for Dapper
builder.Services.AddScoped<IDbConnection>(sp =>
    new NpgsqlConnection("Host=localhost;Port=5432;Database=CourseManagement;Username=postgres;Password=dentager2005"));

// Register service
builder.Services.AddScoped<IGetStudents, GetStudents>();
builder.Services.AddScoped<IGetPayments, GetPayments>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });

}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();