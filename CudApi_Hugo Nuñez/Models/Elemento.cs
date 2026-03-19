using System.Text.Json.Serialization;

namespace CudApi_Hugo_Nuñez.Models
{
    public class Elemento
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public bool Activo { get; set; }

        [JsonIgnore]
        public required Categoria Categoria { get; set; }



    }
}
