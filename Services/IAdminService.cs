
using AutenticacionSegura.ViewModels;

namespace AutenticacionSegura.Services
{
    public interface IAdminService
    {
        Task<List<UsuarioAdministracionViewModel>> ObtenerUsuariosAsync();

        Task<bool> CambiarEstadoUsuarioAsync(
            string idUsuario,
            string idAdministrador);

        Task<(bool Exito, string Mensaje)> CambiarRolUsuarioAsync(
            string idUsuario,
            string nuevoRol,
            string idAdministrador);
    }
}
