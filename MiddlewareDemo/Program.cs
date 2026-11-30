using MiddlewareDemo.Middleware;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var app = builder.Build();
app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 1 Before");
    await next();
    Console.WriteLine("Middleware 1 After");

});
app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 2 before");
    await next();
    Console.WriteLine("Middleware 2 After");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 3 before");
    await next();
    Console.WriteLine("Middleware 3 After");
});

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapGet("/", () => "Welcome to Transflower");
app.MapGet("/products", () =>
{
    return new[]
    {
        new { Id = 1, Name = "Laptop" },
        new { Id = 2, Name = "Keyboard" }
    };
});
app.Run();

