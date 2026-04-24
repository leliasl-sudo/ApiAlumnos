using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("alumnos_LuisElias")]
public class Alumno
{
    [Key]
    public int Carnet { get; set; }

   
    public string Nombre { get; set; }

    
    public string Grado { get; set; }

    
    public string Seccion { get; set; }
}

