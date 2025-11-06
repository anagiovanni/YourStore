using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourStore.API.Models;
    
[Table("Categoria")]
public class Categoria
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Nome { get; set; } 

    [StringLength(300)]
    public string Foto { get; set; }

    public string Cor { get; set; } = "rgba(0,0,0,1)";
}