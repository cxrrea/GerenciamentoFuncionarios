using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.DAL;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Banco de Dados (Supabase)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("GerenciamentoFuncionarios.DAL")
    )
);

// ============================================
//  Autenticação via Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";           // Redireciona para login
        options.LogoutPath = "/Auth/Logout";         // Rota de logout
        options.AccessDeniedPath = "/Auth/Login";    // Se o usuário não tiver permissão
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Sessão de 8h
    });

// ============================================
//  Autorização (todas as páginas exigem login por padrão)
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

// ============================================
// 🔹 Injeção de dependência (Repos + Services)
builder.Services.AddScoped(typeof(Repository<>));
builder.Services.AddScoped<FuncionarioService>();
builder.Services.AddScoped<CargoService>();
builder.Services.AddScoped<JornadaTrabalhoService>();
builder.Services.AddScoped<SalarioService>();
builder.Services.AddScoped<PagamentoService>();

// ============================================
//  Configuração do pipeline
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Ordem correta é importante!
app.UseAuthentication();
app.UseAuthorization();

// ============================================
// Rotas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Dashboard}/{id?}"
);


app.Run();