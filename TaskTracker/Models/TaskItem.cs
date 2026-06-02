using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TaskTracker.Models;


public class TaskItem
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Название обязательно для заполнения")]
    [Display(Name = "Название оборудования")]
    public string Name { get; set; } = string.Empty;
        
    [Required(ErrorMessage = "Инвентарный номер обязателен для заполнения")]
    [Display(Name = "Инвентарный номер")]
    public string InventoryNumber { get; set; } = string.Empty;
        
    [Required(ErrorMessage = "Укажите состояние оборудования")]
    [Display(Name = "Состояние")]
    public string State { get; set; } = string.Empty;

    [Display(Name = "Дата создания")] public DateTime CreatedUtc { get; set; }

}