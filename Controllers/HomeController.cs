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


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAppChatHubServer.ChatHub;
using WebAppChatHubServer.ModeloDatos;
using WebAppChatHubServer.ModeloEntidades;

namespace WebAppChatHubServer.Controllers
{
    public class HomeController : Controller
    {
        private readonly TurnosDatos _turnosDatos;
        private readonly TurnosAtendidosDatos _turnosAtendidosDatos;
        private readonly UsuarioDatos _usuarioDatos;
        private readonly IHubContext<WebAppChatHubServer.ChatHub.ChatHub> _hubContext;

        public HomeController(TurnosDatos turnosDatos, TurnosAtendidosDatos turnosAtendidosDatos, UsuarioDatos usuarioDatos, IHubContext<WebAppChatHubServer.ChatHub.ChatHub> hubContext)
        {
            _turnosDatos = turnosDatos ?? throw new ArgumentNullException(nameof(turnosDatos));
            _turnosAtendidosDatos = turnosAtendidosDatos ?? throw new ArgumentNullException(nameof(turnosAtendidosDatos));
            _usuarioDatos = usuarioDatos ?? throw new ArgumentNullException(nameof(usuarioDatos));
            _hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Turnero()
        {
            return View();
        }

        public IActionResult Prueba()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> TomarTurno(int id)
        {
            ViewBag.IdModulo = id;

            var data = await _turnosDatos.ObtenerModuloYAreaAsync(id);

            ViewBag.NombreModulo = data.Modulo ?? $"Módulo {id}";
            ViewBag.NombreArea = data.Area ?? "Sector desconocido";

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MaxTurnos(short idarea)
        {
            try
            {
                if (idarea <= 0) return BadRequest("idarea inválido");

                var nuevoTurno = new Turnos
                {
                    idarea = idarea,
                    idestatus = 1, // PENDIENTE
                    fechacreacion = DateTime.Now
                };

                short idturnoGenerado = (short)await _turnosDatos.GuardaTurnoAsync(nuevoTurno);
                if (idturnoGenerado <= 0) return StatusCode(500, "Error guardando turno");

                // Actualizar tabla en Index.cshtml
                await ActualizarTablaTurnos();

                return Json(idturnoGenerado);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en MaxTurnos: " + ex.ToString());
                return StatusCode(500, "Error interno del servidor: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AtenderTurno(short idturno, short idarea, short idmodulo)
        {
            try
            {
                if (idturno <= 0 || idarea <= 0 || idmodulo <= 0)
                    return BadRequest("Parámetros inválidos");

                // 🔵 Cambiar estado a EN PROCESO
                await _turnosDatos.ActualizarEstatusTurnoAsync(idturno, idarea, 2);

                var turnoAtendido = new TurnosAtendidos
                {
                    idturno = idturno,
                    idarea = idarea,
                    idmodulo = idmodulo,
                    idestatus = 2,
                    hora_inicio = DateTime.Now,
                    hora_fin = null
                };

                await _turnosAtendidosDatos.GuardaTurnoAtendidoAsync(turnoAtendido);

                // 🔵 PREFIJO
                string prefijo = idarea switch
                {
                    1 => "C",
                    2 => "AP",
                    3 => "EF",
                    4 => "Cert",
                    5 => "Med",
                    _ => ""
                };

                string turnoVisual = $"{prefijo}{idturno}";

                // 🟠 SECTOR
                string sector = await _turnosDatos.ObtenerSectorPorModuloAsync(idmodulo);

                // 🚀 SIGNALR A INDEX
                await _hubContext.Clients.All.SendAsync("ReceiveTurno", turnoVisual);
                await _hubContext.Clients.All.SendAsync("ReceiveAtiende", idmodulo);
                await _hubContext.Clients.All.SendAsync("ReceiveSector", sector);

                // 🔄 Tabla en tiempo real
                await ActualizarTablaTurnos();

                return Json(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en AtenderTurno: " + ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> FinalizarTurno(short idturno, short idarea, short idmodulo)
        {
            try
            {
                if (idturno <= 0 || idarea <= 0 || idmodulo <= 0)
                    return BadRequest("Parámetros inválidos");

                var turnoAtendido = new TurnosAtendidos
                {
                    idturno = idturno,
                    idarea = idarea,
                    idmodulo = idmodulo,
                    idestatus = 3, // ATENDIDO
                    hora_fin = DateTime.Now
                };

                // CAMBIO: Actualizar en lugar de insertar
                await _turnosAtendidosDatos.ActualizarTurnoAtendidoAsync(turnoAtendido);

                // ELIMINA CORRECTAMENTE
                await _turnosDatos.EliminarTurnoAsync(idturno, idarea);

                await ActualizarTablaTurnos();

                return Json(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en FinalizarTurno: " + ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTurnosParaTabla()
        {
            try
            {
                var turnos = await _turnosDatos.ObtenerTurnosParaTablaAsync();
                return Json(turnos);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en GetTurnosParaTabla: " + ex);
                return StatusCode(500, "Error obteniendo turnos: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPrimerTurno(int idModulo)
        {
            try
            {
                if (idModulo <= 0)
                    return BadRequest("Módulo inválido");

                // 1️⃣ Obtener área del módulo
                short idAreaModulo = await _turnosDatos.ObtenerAreaPorModuloAsync(idModulo);

                if (idAreaModulo <= 0)
                    return NotFound("El módulo no tiene área asignada");

                // 2️⃣ Obtener primer turno SOLO de esa área
                var turno = await _turnosDatos.ObtenerPrimerTurnoPorAreaAsync(idAreaModulo);

                if (turno == null)
                    return Json(null);

                // 3️⃣ Prefijo visual
                string prefijo = idAreaModulo switch
                {
                    1 => "C",
                    2 => "AP",
                    3 => "EF",
                    4 => "Cert",
                    5 => "Med",
                    _ => ""
                };

                return Json(new
                {
                    idturno = turno.idturno,
                    idarea = turno.idarea,
                    turno = $"{prefijo}{turno.idturno}"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en ObtenerPrimerTurno: " + ex);
                return StatusCode(500, "Error interno");
            }
        }

        private async Task ActualizarTablaTurnos()
        {
            try
            {
                var turnos = await _turnosDatos.ObtenerTurnosParaTablaAsync();
                await _hubContext.Clients.All.SendAsync("ReceiveTablaTurnos", turnos);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error actualizando tabla: " + ex);
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string usuario, string contraseña)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                ViewBag.Error = "Usuario y contraseña son obligatorios.";
                return View();
            }

            var user = await _usuarioDatos.ValidarLoginAsync(usuario, contraseña);
            if (user != null)
            {
                // Crear sesión simple
                HttpContext.Session.SetString("Usuario", user.usuario);
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Usuario");
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            // Verificar sesión
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario")))
            {
                return RedirectToAction("Login");
            }

            // Obtener métricas iniciales
            var turnosPorEstatus = await _turnosDatos.ObtenerTurnosPorEstatusAsync();
            var turnosPorArea = await _turnosDatos.ObtenerTurnosPorAreaAsync();
            var evolucion = await _turnosDatos.ObtenerEvolucionTurnosAsync();
            var tiempoPromedio = await _turnosDatos.ObtenerTiempoPromedioAtencionAsync();

            ViewBag.TurnosPorEstatus = turnosPorEstatus;
            ViewBag.TurnosPorArea = turnosPorArea;
            ViewBag.Evolucion = evolucion;
            ViewBag.TiempoPromedio = tiempoPromedio;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            var turnosPorEstatus = await _turnosDatos.ObtenerTurnosPorEstatusAsync();
            var turnosPorArea = await _turnosDatos.ObtenerTurnosPorAreaAsync();
            var evolucion = await _turnosDatos.ObtenerTurnosPorModuloAsync();
            var tiempoPromedio = await _turnosDatos.ObtenerTiempoPromedioAtencionAsync();

            return Json(new
            {
                turnosPorEstatus,
                turnosPorArea,
                evolucion,
                tiempoPromedio
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(string usuario, string contraseña)
        {
            try
            {
                // Guardar contraseña en texto plano (cambiar después por encriptación)
                var result = await _usuarioDatos.GuardaUsuarioAsync(new Usuario { usuario = usuario, contraseña = contraseña });

                if (result > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Error al guardar usuario" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR CreateUser: " + ex);
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class LoginController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}