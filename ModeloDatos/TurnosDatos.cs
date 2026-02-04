/*
 * Copyright 2026 Jorge Gaytan
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND.
 */


using Microsoft.Data.SqlClient;
using WebAppChatHubServer.ModeloEntidades;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAppChatHubServer.ModeloDatos
{
    public class TurnosDatos
    {
        private readonly ConexionDB _objConexionDBSQL;

        public TurnosDatos(ConexionDB conexionDB)
        {
            _objConexionDBSQL = conexionDB;
        }

        public async Task<List<Turnos>> BuscaTurnosAsync(string tabla, string sWhere)
        {
            List<Turnos> listaTurnos = new List<Turnos>();
            string sQuery = @"SELECT [idturno], [idarea], [idestatus], [fechacreacion] FROM [TURNOS]";
            if (!string.IsNullOrEmpty(sWhere))
                sQuery += " WHERE " + sWhere;

            try
            {
                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQuery, connection);
                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    listaTurnos.Add(new Turnos()
                    {
                        idturno = reader.IsDBNull(0) ? (short)0 : reader.GetInt16(0),
                        idarea = reader.IsDBNull(1) ? (short)0 : reader.GetInt16(1),
                        idestatus = reader.IsDBNull(2) ? (short)0 : reader.GetInt16(2),
                        fechacreacion = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3)  
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR BuscaTurnosAsync: " + ex);
            }
            return listaTurnos;
        }

        public async Task<int> GuardaTurnoAsync(Turnos objTurnos)
        {
            int res = 0;
            try
            {
                
                string sQueryInsert = "INSERT INTO [TURNOS] ([idarea], [idestatus], [fechacreacion]) " +
                    "VALUES (@idarea, @idestatus, @fechacreacion); SELECT SCOPE_IDENTITY();";  // Obtener el ID generado

                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQueryInsert, connection);

                command.Parameters.AddWithValue("@idarea", objTurnos.idarea);
                command.Parameters.AddWithValue("@idestatus", objTurnos.idestatus);
                command.Parameters.AddWithValue("@fechacreacion", objTurnos.fechacreacion ?? (object)DBNull.Value);  

               
                var result = await command.ExecuteScalarAsync();
                res = Convert.ToInt32(result);  // Retornar el ID generado
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR GuardaTurnoAsync: " + ex);
            }
            return res;
        }

        public async Task<short> MaxTurnosAsync(short idarea)
        {
            short idturno = 0;
            string sQuery = "SELECT ISNULL(MAX([idturno]), 0) AS idturno FROM [dbo].[TURNOS] " +
                            "WHERE [idarea] = @idarea AND YEAR([fechacreacion]) = YEAR(GETDATE())";

            try
            {
                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQuery, connection);
                command.Parameters.AddWithValue("@idarea", idarea);
                await using var reader = await command.ExecuteReaderAsync();

                if (reader != null && await reader.ReadAsync())
                {
                    idturno = reader.IsDBNull(0) ? (short)0 : reader.GetInt16(0);
                    idturno = (idturno == 0) ? (short)1 : (short)(idturno + 1);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR MaxTurnosAsync: " + ex);
            }
            return idturno;
        }

        public async Task<List<object>> ObtenerTurnosParaTablaAsync()
        {
            var turnos = new List<object>();

            string sQuery = @"SELECT t.idturno, t.idarea, t.idestatus,
                             e.descripcion AS estatus, t.fechacreacion
                      FROM TURNOS t
                      INNER JOIN CatEstatus e ON t.idestatus = e.idestatus
                      ORDER BY t.fechacreacion";

            try
            {
                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQuery, connection);
                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    turnos.Add(new
                    {
                        turno = $"{ObtenerPrefijoPorArea(reader.GetInt16(1))}{reader.GetInt16(0)}",
                        puesto = reader.GetInt16(1),
                        sector = ObtenerNombreArea(reader.GetInt16(1)),
                        estatus = reader.GetString(3)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerTurnosParaTablaAsync: " + ex);
            }

            return turnos;
        }

        // Función auxiliar para obtener prefijo por área (hardcodeado para evitar dependencia de BD)
        private string ObtenerPrefijoPorArea(short idarea)
        {
            return idarea switch
            {
                1 => "C",
                2 => "AP",
                3 => "EF",
                4 => "Cert",
                5 => "Med",
                _ => ""
            };
        }
        public string ObtenerNombreArea(short idarea)
        {
            return idarea switch
            {
                1 => "Cajas",
                2 => "Atención al Público",
                3 => "Ejecución Fiscal",
                4 => "Certificaciones",
                5 => "Medidores",
                _ => "Área desconocida"
            };
        }

        public async Task<int> EliminarTurnoAsync(short idturno, short idarea)
        {
            int res = 0;
            try
            {
                string sQuery = "DELETE FROM [TURNOS] WHERE [idturno] = @idturno AND [idarea] = @idarea";

                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQuery, connection);
                command.Parameters.AddWithValue("@idturno", idturno);
                command.Parameters.AddWithValue("@idarea", idarea);

                res = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EliminarTurnoAsync: " + ex);
            }
            return res;
        }
        public async Task<Turnos> ObtenerPrimerTurnoPorAreaAsync(short idarea)
        {
            Turnos turno = null;

            string query = @"
SELECT TOP 1 idturno, idarea, idestatus, fechacreacion
FROM TURNOS WITH (UPDLOCK, READPAST, ROWLOCK)
WHERE idestatus = 1
  AND idarea = @idarea
ORDER BY fechacreacion";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                await using var cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@idarea", idarea);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    turno = new Turnos
                    {
                        idturno = Convert.ToInt16(reader["idturno"]),
                        idarea = Convert.ToInt16(reader["idarea"]),
                        idestatus = Convert.ToInt16(reader["idestatus"]),
                        fechacreacion = reader.IsDBNull(reader.GetOrdinal("fechacreacion")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("fechacreacion"))  // Ya correcto
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerPrimerTurnoPorAreaAsync: " + ex);
            }

            return turno;
        }

        public async Task ActualizarEstatusTurnoAsync(short idturno, short idarea, short idestatus)
        {
            string query = @"
    UPDATE TURNOS
    SET idestatus = @idestatus
    WHERE idturno = @idturno
      AND idarea = @idarea";

            await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
            await cn.OpenAsync();

            await using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@idturno", idturno);
            cmd.Parameters.AddWithValue("@idarea", idarea);
            cmd.Parameters.AddWithValue("@idestatus", idestatus);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<short> ObtenerAreaPorModuloAsync(int idModulo)
        {
            short idarea = 0;

            string query = @"
    SELECT idarea
    FROM MODULOS
    WHERE idmodulo = @idmodulo";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                await using var cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@idmodulo", idModulo);

                var result = await cmd.ExecuteScalarAsync();
                if (result != null)
                    idarea = Convert.ToInt16(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerAreaPorModuloAsync: " + ex);
            }

            return idarea;
        }
        public async Task<string> ObtenerSectorPorModuloAsync(short idmodulo)
        {
            string sector = "";
            Console.WriteLine($"ObtenerSectorPorModuloAsync llamado con idmodulo: {idmodulo}");  

            string query = @"
    SELECT descripcion AS sector  -- Cambiado a 'descripcion' (asumiendo que es el nombre del sector/módulo)
    FROM MODULOS
    WHERE idmodulo = @idmodulo";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                await using var cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@idmodulo", idmodulo);

                var result = await cmd.ExecuteScalarAsync();
                if (result != null)
                    sector = result.ToString();
                Console.WriteLine($"Resultado: {sector}");  
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerSectorPorModuloAsync: " + ex);
                // No recursión: solo log y return vacío
            }

            return sector;
        }
        public async Task<short> LiberarTurnoPorModuloAsync(short idmodulo)
        {
            short idturnoLiberado = 0;

            try
            {
                string query = @"
DECLARE @idturno SMALLINT;

SELECT TOP 1 @idturno = idturno
FROM TURNOS_ATENDIDOS
WHERE idmodulo = @idmodulo
  AND idestatus = 2
ORDER BY hora_inicio DESC;  -- Cambiado a hora_inicio (asumiendo que no hay fecha_actualizacion)

IF @idturno IS NOT NULL
BEGIN
    UPDATE TURNOS
    SET idestatus = 1
    WHERE idturno = @idturno;
END

SELECT ISNULL(@idturno, 0);";

                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                await using var cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@idmodulo", idmodulo);

                var result = await cmd.ExecuteScalarAsync();
                idturnoLiberado = result != null ? Convert.ToInt16(result) : (short)0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR LiberarTurnoPorModuloAsync: " + ex);
            }

            return idturnoLiberado;
        }

        public async Task LiberarTurnosColgadosAsync()
        {
            try
            {
                string query = @"
UPDATE TURNOS
SET idestatus = 1
WHERE idestatus = 2";

                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                await using var cmd = new SqlCommand(query, cn);
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR LiberarTurnosColgadosAsync: " + ex);
            }
        }

        public async Task<(string Modulo, string Area)> ObtenerModuloYAreaAsync(int idmodulo)
        {
            string query = @"
        SELECT 
            m.descripcion AS Modulo,
            a.descripcion AS Area
        FROM MODULOS m
        INNER JOIN CatArea a ON m.idarea = a.idarea
        WHERE m.idmodulo = @idmodulo;
    ";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                await using var cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@idmodulo", idmodulo);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return (
                        reader["Modulo"]?.ToString(),
                        reader["Area"]?.ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerModuloYAreaAsync: " + ex);
            }

            return (null, null);
        }

        public async Task<Dictionary<string, int>> ObtenerTurnosPorEstatusAsync()
        {
            var datos = new Dictionary<string, int>();
            Console.WriteLine("ObtenerTurnosPorEstatusAsync iniciado");  

            // Contar PENDIENTE y EN PROCESO desde TURNOS
            string queryTurnos = @"
        SELECT e.descripcion AS estatus, COUNT(t.idturno) AS cantidad
        FROM TURNOS t
        INNER JOIN CatEstatus e ON t.idestatus = e.idestatus
        WHERE t.idestatus IN (1, 2)  -- 1=PENDIENTE, 2=EN PROCESO
        GROUP BY e.descripcion";

            // Contar ATENDIDO desde TURNOS_ATENDIDOS
            string queryAtendidos = @"
        SELECT 'ATENDIDO' AS estatus, COUNT(ta.idturno) AS cantidad
        FROM TURNOS_ATENDIDOS ta
        WHERE ta.idestatus = 3";  

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();

                // Ejecutar consulta para TURNOS
                await using var cmd1 = new SqlCommand(queryTurnos, cn);
                await using var reader1 = await cmd1.ExecuteReaderAsync();
                while (await reader1.ReadAsync())
                {
                    datos[reader1.GetString(0)] = reader1.GetInt32(1);
                }
                await reader1.CloseAsync();

                // Ejecutar consulta para TURNOS_ATENDIDOS
                await using var cmd2 = new SqlCommand(queryAtendidos, cn);
                await using var reader2 = await cmd2.ExecuteReaderAsync();
                if (await reader2.ReadAsync())
                {
                    datos[reader2.GetString(0)] = reader2.GetInt32(1);  
                }
                Console.WriteLine("ObtenerTurnosPorEstatusAsync completado");  
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerTurnosPorEstatusAsync: " + ex);
               
            }
            return datos;
        }

        public async Task<Dictionary<string, int>> ObtenerTurnosPorAreaAsync()
        {
            var datos = new Dictionary<string, int>();
            string query = @"
        SELECT a.descripcion AS area, COUNT(t.idturno) AS cantidad
        FROM TURNOS t
        INNER JOIN AREAS_ATENCION a ON t.idarea = a.idarea
        GROUP BY a.descripcion";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(query, cn);
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    datos[reader.GetString(0)] = reader.GetInt32(1);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerTurnosPorAreaAsync: " + ex);
            }
            return datos;
        }

        public async Task<List<object>> ObtenerEvolucionTurnosAsync()
        {
            var datos = new List<object>();
            string query = @"
    SELECT CONVERT(DATE, hora_inicio) AS fecha, COUNT(idturno) AS cantidad
    FROM TURNOS_ATENDIDOS
    WHERE hora_inicio IS NOT NULL AND idestatus = 3  -- Filtrar por atendidos
    GROUP BY CONVERT(DATE, hora_inicio)
    ORDER BY fecha";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(query, cn);
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    datos.Add(new { fecha = reader.GetDateTime(0).ToString("yyyy-MM-dd"), cantidad = reader.GetInt32(1) });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerEvolucionTurnosAsync: " + ex);
            }
            return datos;
        }
        public async Task<List<object>> ObtenerTurnosPorModuloAsync()
        {
            var datos = new List<object>();
            string query = @"
    SELECT m.descripcion AS modulo, COUNT(ta.idturno) AS cantidad
    FROM TURNOS_ATENDIDOS ta
    INNER JOIN MODULOS m ON ta.idmodulo = m.idmodulo
    WHERE ta.idestatus = 3  -- Solo atendidos
    GROUP BY m.descripcion
    ORDER BY cantidad DESC";  // Ordenar por cantidad descendente para mejor visualización

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(query, cn);
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    datos.Add(new { modulo = reader.GetString(0), cantidad = reader.GetInt32(1) });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerTurnosPorModuloAsync: " + ex);
            }
            return datos;
        }
        public async Task<int> ObtenerTiempoPromedioAtencionAsync()
        {
            int promedio = 0;
            string query = @"
SELECT ISNULL(AVG(DATEDIFF(MINUTE, ta.hora_inicio, ta.hora_fin)), 0) AS promedio_minutos
FROM TURNOS_ATENDIDOS ta
WHERE ta.idestatus = 3 AND ta.hora_inicio IS NOT NULL AND ta.hora_fin IS NOT NULL";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(query, cn);
                var result = await cmd.ExecuteScalarAsync();
                promedio = Convert.ToInt32(result ?? 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ObtenerTiempoPromedioAtencionAsync: " + ex);
            }
            return promedio;
        }
    }
}