using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Data.Models;

public class ExpenseCategory : EntityBase
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
