using System;

namespace WebAppChatHubServer.ModeloEntidades
{
    public class Turnos
    {
        public short idturno { get; set; }
        public short idarea { get; set; }
        public short idestatus { get; set; }
        public DateTime? fechacreacion { get; set; }  
    }
}