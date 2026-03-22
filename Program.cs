var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- CUSTOM LOGGING MIDDLEWARE ---
app.Use(async (context, next) => 
{
    Console.WriteLine($"[LOG] Processing: {context.Request.Method} {context.Request.Path}");
    await next.Invoke();
    Console.WriteLine($"[LOG] Finished: {context.Response.StatusCode}");
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();