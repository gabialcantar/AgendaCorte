using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgendaCorte.Models
{
    [Table("Cadastro")]
    public class Cadastro
    {
        [Key]
        [Required(ErrorMessage = "Obrigatório definir o nome de usuário que deseja usar na plataforma")]
        public string NickUsuario { get; set; }

        [Required(ErrorMessage = "Obrigatório Inserir o nome")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Obrigatório Inserir o e-mail")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Obrigatório Criar uma senha")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve conter pelo menos 6 caracteres")]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Obrigatório informar o perfil do usuário")]
        [Display(Name = "Perfil")]
        public Perfil Perfil { get; set; }
    }

    public enum Perfil
    {
        [Display(Name = "Quero comprar um carro")]
        QueroComprarUmCarro,

        [Display(Name = "Já tenho um carro")]
        JaTenhoUmCarro
    }
}
