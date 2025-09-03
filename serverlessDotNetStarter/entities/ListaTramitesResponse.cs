using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AwsDotnetCsharp.Entity {
    public class ListaTramitesResponse {
        public int codigo_respuesta { get; set; }
        public string mensaje_respuesta { get; set; }
        public List<ItemTramiteResponse> data { get; set; }
    }

    public class ItemTramiteResponse {
        public int id { get; set; }
        public string nombre { get; set; }
        public decimal precio { get; set; }
        public int estado { get; set; }
        public string fec_registro { get; set; }
        public int usu_registro { get; set; }
        public string fec_ult_act { get; set; }
        public Nullable<int> usu_ult_act { get; set; }
        public string fec_eliminacion { get; set; }
        public Nullable<int> usu_eliminacion { get; set; }
        public bool estado_registro { get; set; }
    }
}