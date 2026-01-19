using System;
using System.Collections.Generic;
using System.Text;

namespace Gestor_de_tareas.Models
{

    public class Tarea {

        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public bool Completada { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Tarea(){

            FechaCreacion = DateTime.Now;
            Completada = false;
        }

    }
    
}
