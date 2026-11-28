
using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Data
{
    public static class IdentitySeeder
    {
        public static async Task InicializarAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            // 1. Crear los roles si todavía no existen
            string[] roles = { "Cliente", "Administrador" };

            foreach (string rol in roles)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    var resultadoRol = await roleManager.CreateAsync(
                        new IdentityRole(rol)
                    );

                    if (!resultadoRol.Succeeded)
                    {
                        throw new Exception(
                            $"No se pudo crear el rol {rol}."
                        );
                    }
                }
            }

            // 2. Obtener los datos privados del administrador
            string? email = configuration["AdminUser:Email"];
            string? password = configuration["AdminUser:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new Exception(
                    "Faltan las credenciales del administrador en User Secrets."
                );
            }

            // 3. Comprobar si el administrador ya existe
            var administrador = await userManager.FindByEmailAsync(email);

            if (administrador == null)
            {
                // 4. Crear el usuario administrador
                administrador = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    NombreCompleto = "Administrador del Sistema",
                    EstaActivo = true,
                    EmailConfirmed = true
                };

                var resultadoUsuario = await userManager.CreateAsync(
                    administrador,
                    password
                );

                if (!resultadoUsuario.Succeeded)
                {
                    string errores = string.Join(
                        ", ",
                        resultadoUsuario.Errors.Select(e => e.Description)
                    );

                    throw new Exception(
                        $"No se pudo crear el administrador: {errores}"
                    );
                }
            }

            // 5. Asignar el rol Administrador si todavía no lo tiene
            if (!await userManager.IsInRoleAsync(
                administrador, "Administrador"))
            {
                await userManager.AddToRoleAsync(
                    administrador, "Administrador"
                );
            }
        }
    }
}
