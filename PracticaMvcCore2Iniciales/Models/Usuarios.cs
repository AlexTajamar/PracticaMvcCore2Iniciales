using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticaMvcCore2Iniciales.Models
{
    [Table("USUARIOS")]
    public class Usuarios
    {
        [Key]
        [Column("IdUsuario")]
        public int IdUsuario { get; set; }
        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Apellidos")]
        public string Apellido { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("Pass")]
        public string Pass { get; set; }

        [Column("Foto")]
        public string Foto { get; set; }

    }
}
