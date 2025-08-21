
using System.ComponentModel.DataAnnotations;

namespace createAPI.Models
{
    public class Tarefas
    {
        [Key]
        public int Id { get; set; } // O entity declara automáticamente como PK no DB

        [Required(ErrorMessage = "Titulo da tarefa é obrigatório")]
        [MaxLength(50, ErrorMessage = "O titulo deve ter no máximo 50 caracteres")]
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }


        [Required(ErrorMessage = "Status da tarefa é obrigatório")]
        [MaxLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres")]
        public string? Status { get; set; }
        public DateTime Data { get; set; }

    }
}