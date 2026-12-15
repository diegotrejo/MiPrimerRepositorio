using System.ComponentModel.DataAnnotations;

namespace AppUtn.Api.Models
{

    // CODE FIRST
    public class Producto
    {
        [Key]
        public int Id { get; set; }   // PK
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public String UnidadMedida { get; set; }
        public double Precio { get; set; }
        public double Iva { get; set; }
        public int Stock { get; set; }
        public string Clasificacion { get; set; }
    }
}
