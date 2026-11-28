
using AutenticacionSegura.Data;
using AutenticacionSegura.Models;
using AutenticacionSegura.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Conectar la aplicación con SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// 2. Configurar ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Configuración de contraseñas
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Cada usuario debe tener un correo diferente
    options.User.RequireUniqueEmail = true;

    // Bloqueo temporal por intentos fallidos
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. Configurar la duración de los tokens de recuperación
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromMinutes(30);
});

// 4. Configurar la cookie de autenticación
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "AutenticacionSegura.Cookie";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;

    // En desarrollo permite HTTP local; en producción exige HTTPS
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});

// 5. Configurar MVC y protección antifalsificación
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// 6. Configurar el servicio de correo electrónico
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
);

// Registrar el servicio de envío de correos
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IAdminService, AdminService>();

// 7. Construir la aplicación
var app = builder.Build();

// 8. Crear automáticamente los roles y el administrador inicial
using (var scope = app.Services.CreateScope())
{
    var servicios = scope.ServiceProvider;

    var userManager =
        servicios.GetRequiredService<UserManager<ApplicationUser>>();

    var roleManager =
        servicios.GetRequiredService<RoleManager<IdentityRole>>();

    var configuration =
        servicios.GetRequiredService<IConfiguration>();

    await IdentitySeeder.InicializarAsync(
        userManager,
        roleManager,
        configuration
    );
}

// 9. Configurar el entorno y los archivos estáticos
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 10. Activar autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// 11. Configurar las rutas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Ejecutar la aplicación
app.Run();
