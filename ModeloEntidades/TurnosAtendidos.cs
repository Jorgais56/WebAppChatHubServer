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

namespace WebAppChatHubServer.ModeloEntidades
{
    public class TurnosAtendidos
    {
        public short idturno { get; set; }
        public short idarea { get; set; }
        public short idmodulo { get; set; }
        public short idestatus { get; set; }
        public DateTime? hora_inicio { get; set; }  // Cambiado a DateTime?
        public DateTime? hora_fin { get; set; }     // Cambiado a DateTime?
    }
}