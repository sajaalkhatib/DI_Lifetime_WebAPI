using DI_Lifetime_WebAPI.Models;
using DI_Lifetime_WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMessageService, EmailService>(); // Singleton
builder.Services.AddScoped<UserContext>();                      // Scoped
builder.Services.AddTransient<NotificationService>();
builder.Logging.AddConsole(); // هذا يضمن ظهور اللوج بالكونسول

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
