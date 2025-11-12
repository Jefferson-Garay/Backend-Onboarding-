using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using Onboarding.CORE.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

//get connection string
var connectionString = builder.Configuration.GetConnectionString("DevConnection");
//add dbcontext
builder.Services.AddDbContext<OnboardingDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddTransient<IActividadesRepository,ActividadesRepository>();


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
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
