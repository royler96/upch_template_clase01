using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AwsDotnetCsharp.Entity {
    public class ListaUnidadesResponse {
        public int codigo_respuesta { get; set; }
        public string mensaje_respuesta { get; set; }
        public List<ItemUnidadResponse> data { get; set; }
    }

    public class ItemUnidadResponse {        
        public string COD_UNIDAD { get; set; }
        public int ID_DEPENDENCIA { get; set; }
        public string NOM_UNIDAD { get; set; }
    }
}