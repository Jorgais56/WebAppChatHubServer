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


using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using WebAppChatHubServer.ModeloDatos;
using Microsoft.Extensions.DependencyInjection;

namespace WebAppChatHubServer.ChatHub
{
    public class ChatHub : Hub
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private static Dictionary<string, short> ModulosConectados = new();

        public ChatHub(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        
        // REGISTRO DE MÓDULO
   
        public async Task RegistrarModulo(short idmodulo)
        {
            try
            {
                ModulosConectados[Context.ConnectionId] = idmodulo;
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR RegistrarModulo: " + ex);
            }
        }

      
        // CONEXIÓN
       
        public override async Task OnConnectedAsync()
        {
            try
            {
                await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR OnConnectedAsync: " + ex);
            }

            await base.OnConnectedAsync();
        }
        
        // DESCONEXIÓN
        
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            try
            {
                if (ModulosConectados.TryGetValue(Context.ConnectionId, out short idmodulo))
                {
                    using var scope = _scopeFactory.CreateScope();
                    var turnosDatos = scope.ServiceProvider.GetRequiredService<TurnosDatos>();

                    // LIBERAR TURNO DEL MÓDULO
                    var idturnoLiberado = await turnosDatos.LiberarTurnoPorModuloAsync(idmodulo);

                    // ACTUALIZAR TABLA EN TIEMPO REAL
                    var turnos = await turnosDatos.ObtenerTurnosParaTablaAsync();
                    await Clients.All.SendAsync("ReceiveTablaTurnos", turnos);

                    ModulosConectados.Remove(Context.ConnectionId);
                }

                await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR OnDisconnectedAsync: " + ex);
            }

            await base.OnDisconnectedAsync(exception);
        }

       
        // MÉTODOS EXISTENTES
       
        public async Task SendMessage(string user, string message)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveMessage", user, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendMessage: " + ex);
            }
        }

        [HubMethodName("SendImprimeTomaTurno")]
        public async Task SendImprimeTomaTurno(int idtomaturno)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveImprimeTomaTurno", idtomaturno);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendImprimeTomaTurno: " + ex);
            }
        }

        [HubMethodName("SendTurno")]
        public async Task SendTurno(int idtomaturno)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveTurno", idtomaturno);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendTurno: " + ex);
            }
        }

        [HubMethodName("SendAtiende")]
        public async Task SendAtiende(int idmodulo)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveAtiende", idmodulo);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendAtiende: " + ex);
            }
        }

        [HubMethodName("SendSector")]
        public async Task SendSector(string sector)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveSector", sector);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendSector: " + ex);
            }
        }

        [HubMethodName("SendTablaTurnos")]
        public async Task SendTablaTurnos(List<object> turnos)
        {
            try
            {
                await Clients.All.SendAsync("ReceiveTablaTurnos", turnos);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendTablaTurnos: " + ex);
            }
        }

        [HubMethodName("SendDashboardUpdate")]
        public async Task SendDashboardUpdate()
        {
            try
            {
                await Clients.All.SendAsync("ReceiveDashboardUpdate");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR SendDashboardUpdate: " + ex);
            }
        }
    }
}