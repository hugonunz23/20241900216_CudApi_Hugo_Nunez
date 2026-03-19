using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace CudApi_Hugo_Nuñez.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public bool Activo { get; set; }

        [JsonIgnore]

        public  required List<Elemento> Elementos { get; set; }










    }
}
