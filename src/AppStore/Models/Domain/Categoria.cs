using System.ComponentModel.DataAnnotations;

namespace AppStore.Models.Domain
{
    public class Categoria
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "El campo {0} es requerido")]
        public string Nombre { get; set; } = string.Empty;

        public virtual ICollection<Libro> LibroRelationList { get; set; } = new HashSet<Libro>();
        public virtual ICollection<LibroCategoria> LibroCategoriaRelationList { get; set; } = new HashSet<LibroCategoria>();
    }
}