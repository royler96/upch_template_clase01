using System;
using System.Collections.Generic;

namespace AwsDotnetCsharp.Entity {
    public class ListaPersonaResponse {
        public int codigo_respuesta { get; set; }
        public string mensaje_respuesta { get; set; }
        public List<ItemPersonaResponse> data { get; set; }
    }

    public class ItemPersonaResponse {
       public int c_cpersona { get; set; }
        public string c_ape_paterno { get; set; }
        public string c_ape_materno { get; set; }
        public string c_ape_conyuge { get; set; }
        public string c_nombre { get; set; }
        public string c_dpersona { get; set; }
    }
}