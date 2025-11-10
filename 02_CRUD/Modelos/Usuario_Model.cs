using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace _02_CRUD.Modelos
{
    public class Usuario_Model
    {
        public int Usuario_Id  { get; set; }
        public string Nombre_Usuario { get; set; }
        public string Apellido_Usuario { get; set; }
        public DateTime Fecha_Ingreso { get; set; }
        public string Cedula_Usuario { get; set; }
        public bool Estado { get; set; }
        public string Contrasenia { get; set; }

     



    }
}

