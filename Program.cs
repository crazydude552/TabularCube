var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware BEFORE app.Run()
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run(); // This must be the LAST line
