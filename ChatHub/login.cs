using Microsoft.AspNetCore.SignalR;

namespace WebAppChatHubServer.ChatHub
{
    public class login : Hub
    {
        public async Task SendTurno(string idTurno)
        {
            await Clients.All.SendAsync("ReceiveTurno", idTurno);
        }

        public async Task SendModulo(string idModulo)
        {
            await Clients.All.SendAsync("ReceiveAtiende", idModulo);
        }
    }
}
