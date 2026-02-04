using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAppChatHubServer
{
    public class BuscadorCatalogo
    {
        private readonly ConexionDB _conexionDB;

        // Constructor con inyección de dependencia
        public BuscadorCatalogo(ConexionDB conexionDB)
        {
            _conexionDB = conexionDB;
        }

        public async Task<List<Catalogo>> BuscaCatalogoAsync(string Indice, string Desc, string Tabla, string SWhere)
        {
            List<Catalogo> ListaCatalogo = new List<Catalogo>();
            string SQuery = "SELECT " + Indice + ", " + Desc + " FROM " + Tabla;
            if (!string.IsNullOrEmpty(SWhere))
                SQuery += " WHERE " + SWhere;

            try
            {
                await using var connection = new SqlConnection(_conexionDB.CadenaConexion);
                await connection.OpenAsync();

                await using var command = new SqlCommand(SQuery, connection);
                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    ListaCatalogo.Add(new Catalogo()
                    {
                        Indice = reader.IsDBNull(0) ? string.Empty : reader[0]?.ToString() ?? string.Empty,
                        Descripcion = reader.IsDBNull(1) ? string.Empty : reader[1]?.ToString() ?? string.Empty
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR BuscaCatalogoAsync: " + ex);
            }

            return ListaCatalogo;
        }
    }
}