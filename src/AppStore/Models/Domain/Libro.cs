using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppStore.Models.Domain
{
    public class Libro
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Autor { get; set; } = string.Empty;

        public string Imagen { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Fecha de Publicación")]
        public string CreateDate { get; set; } = string.Empty;

        public virtual ICollection<Categoria> CategoriaRelationList { get; set; } = new HashSet<Categoria>();

        public virtual ICollection<LibroCategoria> LibroCategoriaRelationList { get; set; } = new HashSet<LibroCategoria>();

        [NotMapped]
        public List<int> Categorias { get; set; } = [];

        [NotMapped]
        public string NombreCategoria { get; set; } = string.Empty;

        [NotMapped]
        [Display(Name = "Cargar Imagen")]
        public IFormFile? ImageFile { get; set; }

        [NotMapped]
        public IEnumerable<SelectListItem> CategoriasList { get; set; } = [];

        [NotMapped]
        public MultiSelectList? MultiCategoriasList { get; set; }
    }
}