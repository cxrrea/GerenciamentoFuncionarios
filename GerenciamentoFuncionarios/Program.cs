using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração do DbContext com Supabase
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"), // corresponde ao appsettings.json
        b => b.MigrationsAssembly("GerenciamentoFuncionarios.DAL") // garante que as migrations vão para o DAL
    )
);

// Registro do repositório genérico
builder.Services.AddScoped(typeof(Repository<>));

// Services da BLL
builder.Services.AddScoped<FuncionarioService>();
builder.Services.AddScoped<CargoService>();
builder.Services.AddScoped<JornadaTrabalhoService>();
builder.Services.AddScoped<SalarioService>();
builder.Services.AddScoped<PagamentoService>();

// Autenticação via Cookie
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", config =>
    {
        config.LoginPath = "/Auth/Login"; // rota de login padrão
    });

// Controllers + Views (MVC)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware de autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

// Roteamento padrão
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
