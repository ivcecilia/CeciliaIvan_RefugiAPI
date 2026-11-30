using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CeciliaIvan_RefugiAPI.Models;

public class Visita
{
    [Key]
    public int VisitaID { get; set; }
    public DateTime Data{ get; set; }
    [Required]
    public Motiu Motiu{ get; set; }
    [Required]
    public int Cost { get; set; }
    [Required, JsonIgnore]
    public virtual Animal AnimalVisitat { get; set; }
    
    public Visita()
    {
        Data = DateTime.Now;
        
    }
}