using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoApp.Models
{
    public class Articulo
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int IdMarca { get; set; }
        public int IdCategoria { get; set; }
        public decimal Precio { get; set; }

        // Propiedades de navegación (para mostrar)
        public string MarcaDescripcion { get; set; }
        public string CategoriaDescripcion { get; set; }

        // Lista de imágenes
        public List<Imagen> Imagenes { get; set; } = new List<Imagen>();
    }
}