using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Productos
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string UrlImagen { get; set; } = "";

        [Timestamp]
        public byte[]? Versions { get; set; }
    }
}
