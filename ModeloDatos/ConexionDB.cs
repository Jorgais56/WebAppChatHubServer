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
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace WebAppChatHubServer
{
    public class ConexionDB
    {
        private readonly string CadenaConexionSQL;

        // Constructor público que recibe IConfiguration para inyección automática
        public ConexionDB(IConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            CadenaConexionSQL = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Cadena de conexión no encontrada en appsettings.json");
        }

        public string CadenaConexion => CadenaConexionSQL;

        // Método para ejecutar comandos INSERT, UPDATE, DELETE
        public async Task<int> InsertUpateDeleteAsync(string squery)
        {
            int result = 0;
            try
            {
                await using var connection = new SqlConnection(CadenaConexionSQL);
                await connection.OpenAsync();
                await using var command = new SqlCommand(squery, connection);
                command.CommandTimeout = 500;
                result = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error InsertUpateDeleteAsync: " + ex);
                result = 0;
            }
            return result;
        }
    }
}