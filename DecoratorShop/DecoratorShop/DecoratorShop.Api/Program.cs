using DecoratorShop.Api.Notifications;
using DecoratorShop.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Long-lived, shared state
builder.Services.AddSingleton<ProductCatalog>();
builder.Services.AddSingleton<OrderStore>();

// Per-request: one DeliveryLog collects what every channel sent for that request
builder.Services.AddScoped<DeliveryLog>();
builder.Services.AddScoped<NotifierFactory>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
