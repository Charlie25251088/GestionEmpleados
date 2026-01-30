namespace GestionEmpleados.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

   
    
        public class Empleado
        {
            [Key]
            public int empleado_id { get; set; }

            public string nombre { get; set; }
            public string apellido { get; set; }
            public string email { get; set; }
            public string telefono { get; set; }

            // FK
            public int departamento_id { get; set; }

            [ForeignKey("departamento_id")]
            public Departamento Departamento { get; set; }
        }
    }



