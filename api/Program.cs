using api.data;
using api.repositoties;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddScoped<IUserRepository, UserRepository>(); // same instance for the same request
// builder.Services.AddSingleton<IUserRepository, UserRepository>();  single copy of the object during the application lifetime
// builder.Services.AddTransient<IUserRepository, UserRepository>();  new instance every time the service is requested
builder.Services.AddOpenApi();
builder.Services.AddControllers(); // important pour que le programme puisse recevoir des requêtes HTTP



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers(); // important pour que le programme puisse recevoir des requêtes HTTP


app.Run();



