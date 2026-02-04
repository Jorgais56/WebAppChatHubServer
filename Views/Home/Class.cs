using Microsoft.AspNetCore.Rewrite;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using WebAppChatHubServer;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

< !DOCTYPE html >
< html lang = "es" >
< head >
  < meta charset = "utf-8" />
  < meta name = "viewport" content = "width=device-width,initial-scale=1" />
  < title > Login - Admin </ title >

  < style >
    :root{
      --bg:#d7eaff;
      --primary:#1e88e5;
      --card:#ffffff;
      --muted:#777;
    }

    *{ box - sizing:border - box}
html, body{height:100 %}
    body{
      margin:0;
font - family:Inter, system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial;
background: var(--bg);
display: flex;
align - items:center;
justify - content:center;
padding: 20px;
    }

    .login - wrap{ width: 100 %; max - width:420px}
    .login - card{
background: var(--card);
padding: 36px;
    border - radius:12px;
    box - shadow:0 6px 20px rgba(15,30,60,0.08);
    text - align:center;
}

    .avatar{margin-bottom:12px}
    .title{margin:0 0 18px; font - size:20px; color:#123}

    .field{ display: block; text - align:left; margin - bottom:14px}
    .field span { display:block; color:var(--muted); font-size:13px; margin-bottom:6px }
    .field input
{
    width:100%;
    padding:12px 14px;
    border:1px solid #d0d7de;
      border-radius:8px;
    font-size:15px;
    outline:none;
}
    .field input:focus{box-shadow:0 0 0 4px rgba(30,136,229,0.06); border - color:var(--primary)}

    .opts{
      display:flex;
justify - content:space - between;
align - items:center;
font - size:13px;
color: var(--muted);
margin - bottom:16px;
    }

    .btn{
      width:100 %;
background: var(--primary);
color: white;
padding: 12px 14px;
border: 0;
border - radius:8px;
font - size:15px;
cursor: pointer;
    }
    .btn: active{ transform: translateY(1px)}
    .msg{margin-top:12px; color:#b00020;font-size:14px;min-height:20px}

    @media(max - width:420px){
      .login - card{ padding: 22px; border - radius:10px}
      .title{ font - size:18px}
}
  </ style >
</ head >

< body >
  < main class= "login-wrap" >
    < div class= "login-card" >

      < div class= "avatar" >
        < svg width = "80" height = "80" viewBox = "0 0 24 24" >
          < circle cx = "12" cy = "8" r = "3.5" fill = "#1e88e5" />
          < path d = "M4 20c0-4.4 3.6-8 8-8s8 3.6 8 8" fill = "#1e88e5" opacity = "0.15" />
        </ svg >
      </ div >

      < h2 class= "title" > Bienvenido </ h2 >

      < label class= "field" >
        < span > Username </ span >
        < input id = "username" type = "text" autocomplete = "username" >
      </ label >

      < label class= "field" >
        < span > Password </ span >
        < input id = "password" type = "password" autocomplete = "current-password" >
      </ label >

      < div class= "opts" >
        < label >< input id = "remember" type = "checkbox" > Recordarme </ label >
        < a href = "#" class= "forgot" > Olvidé mi contraseña</a>
      </div>

      <button id = "loginBtn" class= "btn" > LOGIN </ button >

      < div id = "msg" class= "msg" aria - live = "polite" ></ div >

    </ div >
  </ main >



  < script >
   
    document.getElementById('loginBtn').addEventListener('click', doLogin);
document.addEventListener('keydown', (e) => {
    if (e.key === 'Enter') doLogin();
});

function showMsg(text, isError = true)
{
    const el = document.getElementById('msg');
    el.style.color = isError ? '#b00020' : '#0b6';
    el.textContent = text;
}

function doLogin()
{
    const user = document.getElementById('username').value.trim();
    const pass = document.getElementById('password').value;
    const remember = document.getElementById('remember').checked ? 1 : 0;

if (!user || !pass)
{
    showMsg('Por favor completa ambos campos.');
    return;
}

showMsg('Verificando...', false);

const data = new URLSearchParams();
data.append('username', user);
data.append('password', pass);
data.append('remember', remember);

fetch('../A_PHP/backend-login.php', {
method: 'POST',
        body: data,
        credentials: 'same-origin'
      })
      .then(r => r.json())
      .then(json => {
          if (json && json.status === 'ok')
          {
              window.location.href = '../A_HTML/Dashboard.html';
          }
          else
          {
              showMsg(json && json.message ? json.message : 'Credenciales incorrectas.');
          }
      })
      .catch(err => {
          console.error(err);
          showMsg('Error de conexión. Intenta nuevamente.');
      });
    }
  </ script >

</ body >
</ html >
