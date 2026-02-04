namespace WebAppChatHubServer
{
    public class LoginGeneralDatos
    {
        private readonly ConexionDB _conexionDB;

        public LoginGeneralDatos(ConexionDB conexionDB)
        {
            _conexionDB = conexionDB;
        }

        // Aquí implementa tus métodos usando _conexionDB.CadenaConexion
        // Ejemplo:
        // public async Task<bool> ValidarUsuarioAsync(string usuario, string password) { ... }
    }
}