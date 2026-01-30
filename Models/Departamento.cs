namespace GestionEmpleados.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Departamento
    {
        [Key]
        public int departamento_id { get; set; }

        [Required]
        public string nombre { get; set; }

        [Required]
        public string ubicacion { get; set; }

        [Required]
        public string jefe_departamento { get; set; }

        [Required]
        public string extension { get; set; }

        public List<Empleado> Empleados { get; set; }
    }


}
