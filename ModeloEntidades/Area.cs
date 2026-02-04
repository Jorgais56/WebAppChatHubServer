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

namespace WebAppChatHubServer
{
    public class Area
    {
        public int Indice { get; set; }
        public int IndiceAreaPadre { get; set; }
        public string AreaDescripcion { get; set; }
        public int usuIdSeguridad { get; set; }
        public string Prefijo { get; set; }
        public bool Activo { get; set; }
        public bool EsCaja { get; set; }
        public int Caja { get; set; }
        public bool UnidadAdministrativa { get; set; }
        public int Estado { get; set; }
        public Area()
        {
        }
    }
}
