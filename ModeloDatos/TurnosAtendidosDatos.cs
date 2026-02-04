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
    public class TurnosAtendidosDatos
    {
        private readonly ConexionDB _objConexionDBSQL;

        public TurnosAtendidosDatos(ConexionDB conexionDB)
        {
            _objConexionDBSQL = conexionDB;
        }

        public async Task<List<TurnosAtendidos>> BuscaTurnosAsync(string Tabla, string SWhere)
        {
            List<TurnosAtendidos> ListaTurnos = new List<TurnosAtendidos>();
            string SQuery = @"SELECT [idturno], [idarea], [idmodulo], [idestatus], [hora_inicio], [hora_fin]
                              FROM [TURNOS_ATENDIDOS]";
            if (!string.IsNullOrEmpty(SWhere))
                SQuery += " WHERE " + SWhere;

            try
            {
                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(SQuery, connection);
                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    ListaTurnos.Add(new TurnosAtendidos()
                    {
                        idturno = reader.IsDBNull(0) ? (short)0 : reader.GetInt16(0),
                        idarea = reader.IsDBNull(1) ? (short)0 : reader.GetInt16(1),
                        idmodulo = reader.IsDBNull(2) ? (short)0 : reader.GetInt16(2),
                        idestatus = reader.IsDBNull(3) ? (short)0 : reader.GetInt16(3),
                        hora_inicio = reader.IsDBNull(4) ? null : reader.GetDateTime(4),  // Cambiado a GetDateTime
                        hora_fin = reader.IsDBNull(5) ? null : reader.GetDateTime(5)     // Cambiado a GetDateTime
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR BuscaTurnosAsync: " + ex.ToString());
            }

            return ListaTurnos;
        }

        public async Task<int> GuardaTurnoAtendidoAsync(TurnosAtendidos objTurnos)
        {
            int res = 0;
            try
            {
                string sQueryInsert = @"INSERT INTO [TURNOS_ATENDIDOS] ([idturno], [idarea], [idmodulo], [idestatus], [hora_inicio], [hora_fin])
                                        VALUES (@idturno, @idarea, @idmodulo, @idestatus, @hora_inicio, @hora_fin)";

                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQueryInsert, connection);

                command.Parameters.AddWithValue("@idturno", objTurnos.idturno);
                command.Parameters.AddWithValue("@idarea", objTurnos.idarea);
                command.Parameters.AddWithValue("@idmodulo", objTurnos.idmodulo);
                command.Parameters.AddWithValue("@idestatus", objTurnos.idestatus);
                command.Parameters.AddWithValue("@hora_inicio", objTurnos.hora_inicio ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@hora_fin", objTurnos.hora_fin ?? (object)DBNull.Value);

                res = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR GuardaTurnoAtendidoAsync: " + ex.ToString());
            }
            return res;
        }

        public async Task<int> ActualizarTurnoAtendidoAsync(TurnosAtendidos objTurnos)
        {
            int res = 0;
            try
            {
                string sQueryUpdate = @"UPDATE [TURNOS_ATENDIDOS] 
                                        SET [idmodulo] = @idmodulo, [idestatus] = @idestatus, [hora_fin] = @hora_fin
                                        WHERE [idturno] = @idturno AND [idarea] = @idarea";

                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQueryUpdate, connection);

                command.Parameters.AddWithValue("@idturno", objTurnos.idturno);
                command.Parameters.AddWithValue("@idarea", objTurnos.idarea);
                command.Parameters.AddWithValue("@idmodulo", objTurnos.idmodulo);
                command.Parameters.AddWithValue("@idestatus", objTurnos.idestatus);
                command.Parameters.AddWithValue("@hora_fin", objTurnos.hora_fin ?? (object)DBNull.Value);

                res = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ActualizarTurnoAtendidoAsync: " + ex.ToString());
            }
            return res;
        }

        public async Task<short> MaxTurnosAsync()
        {
            short idturno = 0;
            string SQuery = @"SELECT ISNULL(MAX([idturno]),0) AS idturno
                              FROM [dbo].[TURNOS]
                              WHERE YEAR([fechacreacion]) = YEAR(GETDATE())";

            try
            {
                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(SQuery, connection);
                await using var reader = await command.ExecuteReaderAsync();

                if (reader != null && await reader.ReadAsync())
                {
                    idturno = reader.IsDBNull(0) ? (short)0 : reader.GetInt16(0);
                    if (idturno == 0)
                        idturno = 1;
                    else
                        idturno += 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR MaxTurnosAsync: " + ex.ToString());
            }

            return idturno;
        }
    }
}