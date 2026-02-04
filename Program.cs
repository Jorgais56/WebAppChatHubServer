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

using WebAppChatHubServer.ChatHub;
using WebAppChatHubServer;
using WebAppChatHubServer.ModeloDatos;

var builder = WebApplication.CreateBuilder(args);


// SERVICIOS

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

// Conexión DB
builder.Services.AddSingleton<ConexionDB>();

// Servicios de datos
builder.Services.AddScoped<TurnosDatos>();
builder.Services.AddScoped<TurnosAtendidosDatos>();
builder.Services.AddScoped<UsuarioDatos>();  
builder.Services.AddScoped<LoginGeneralDatos>();
builder.Services.AddScoped<UsuarioDatos>();


// Configurar sesiones para login
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();


// LIBERAR TURNOS COLGADOS AL INICIAR

using (var scope = app.Services.CreateScope())
{
    var turnosDatos = scope.ServiceProvider.GetRequiredService<TurnosDatos>();
    await turnosDatos.LiberarTurnosColgadosAsync();
}


// PIPELINE

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession(); 

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapHub<ChatHub>("/ChatHub");

app.Run();