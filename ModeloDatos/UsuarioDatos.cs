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
using System.Threading.Tasks;

namespace WebAppChatHubServer.ModeloDatos
{
    public class UsuarioDatos
    {
        private readonly ConexionDB _objConexionDBSQL;

        public UsuarioDatos(ConexionDB conexionDB)
        {
            _objConexionDBSQL = conexionDB;
        }

        public async Task<Usuario> ValidarLoginAsync(string usuario, string contraseña)
        {
            Usuario user = null;
            string query = "SELECT idusuario, usuario, contraseña FROM USUARIOS WHERE usuario = @usuario AND contraseña = @contraseña";

            try
            {
                await using var cn = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    user = new Usuario
                    {
                        idusuario = reader.GetInt32(0),
                        usuario = reader.GetString(1),
                        contraseña = reader.GetString(2)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ValidarLoginAsync: " + ex);
            }
            return user;
        }

        // Método agregado para guardar usuario
        public async Task<int> GuardaUsuarioAsync(Usuario objUsuario)
        {
            int res = 0;
            try
            {
                string sQueryInsert = "INSERT INTO [USUARIOS] ([usuario], [contraseña]) VALUES (@usuario, @contraseña); SELECT SCOPE_IDENTITY();";

                await using var connection = new SqlConnection(_objConexionDBSQL.CadenaConexion);
                await connection.OpenAsync();
                await using var command = new SqlCommand(sQueryInsert, connection);

                command.Parameters.AddWithValue("@usuario", objUsuario.usuario);
                command.Parameters.AddWithValue("@contraseña", objUsuario.contraseña);

                var result = await command.ExecuteScalarAsync();
                res = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR GuardaUsuarioAsync: " + ex);
            }
            return res;
        }
    }
}