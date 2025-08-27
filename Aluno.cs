using System.ComponentModel.DataAnnotations;

namespace Aula20._08
{
    public class Aluno
    {
        [Required(ErrorMessage = "Nome é obrigatorio")]
        [MaxLength(3, ErrorMessage = "Nome deve ter no maximo 3 caracteres")]
        [MinLength(20, ErrorMessage = "Nome deve ter no minimo 20 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "CPF é obrigatorio")]
        public string CPF { get; set; }

        [Range(18, 80, ErrorMessage = "Idade deve ser entre 18 e 80 anos")]
        public int Idade { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }
}
