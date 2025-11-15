using Microsoft.EntityFrameworkCore;
using Frellas1.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar services
builder.Services.AddScoped<Frellas1.Services.ILoginService, Frellas1.Services.LoginService>();
builder.Services.AddScoped<Frellas1.Services.IPasswordHashService, Frellas1.Services.PasswordHashService>();
builder.Services.AddScoped<Frellas1.Services.IFreelancerService, Frellas1.Services.FreelancerService>();
builder.Services.AddScoped<Frellas1.Services.IEmpresaService, Frellas1.Services.EmpresaService>();
builder.Services.AddScoped<Frellas1.Services.IFreelancer_DisponibilidadeServices, Frellas1.Services.Freelancer_DisponibilidadeServices>();
builder.Services.AddScoped<Frellas1.Services.IEventoService, Frellas1.Services.EventoService>();
builder.Services.AddScoped<Frellas1.Services.IEvento_FreelancerService, Frellas1.Services.Evento_FreelancerService>();
builder.Services.AddScoped<Frellas1.Services.IEvento_FuncaoService, Frellas1.Services.Evento_FuncaoService>();
builder.Services.AddScoped<Frellas1.Services.IFreelancer_FuncaoService, Frellas1.Services.Freelancer_FuncaoService>();
builder.Services.AddScoped<Frellas1.Services.IFuncaoServices, Frellas1.Services.FuncaoServices>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(typeof(Frellas1.AutoMappers.AutoMappersProfile).Assembly);

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://127.0.0.1:5500")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS before Authorization
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
