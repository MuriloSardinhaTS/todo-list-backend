using System.ComponentModel.DataAnnotations;

namespace ToDoListAPI.Models
{
    public class TaskItem
{
    public int id { get; set; } // Deixe minúsculo se o JSON do Front for minúsculo
    public string titulo { get; set; }
    public bool concluido { get; set; }
}
}