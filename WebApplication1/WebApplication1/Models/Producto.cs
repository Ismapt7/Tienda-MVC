using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public partial class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = null!;

    [StringLength(150, ErrorMessage = "El detalle no puede tener más de 150 caracteres.")]
    [Display(Name = "Detalle")]
    public string? Detalle { get; set; }

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0, 99999999.99, ErrorMessage = "El precio no puede ser negativo.")]
    [Display(Name = "Precio")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Stock")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    public virtual Categoria? Categoria { get; set; } = null!;
}
