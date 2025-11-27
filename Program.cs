using WebAPI_DI.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1️⃣ Create DI Container
var serviceProvider = new ServiceCollection()
    // Register service
    .AddTransient<IMessageService, EmailService>()  // You can swap to SmsService easily
    .AddTransient<Notification>()
    .BuildServiceProvider();

// 2️⃣ Resolve dependencies
var notification = serviceProvider.GetService<Notification>();

// 3️⃣ Use the class
notification.Alert("Hello Dependency Injection!");

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRequestLogging();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
