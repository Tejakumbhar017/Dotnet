using CustomerAPI.Repositories;
using CustomerAPI.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<ICustomerRepository,CustomerRepository>();
builder.Services.AddScoped<ICustomerServices, CustomerServices>();

var app = builder.Build();
app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 1 Before");
    await next();
    Console.WriteLine("Middleware 1 After");

});
app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 2 Before");
    await next();
    Console.WriteLine("Middleware 2 After");

});

app.MapControllers();
app.Run();
