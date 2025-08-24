using System.ComponentModel.DataAnnotations;

namespace AgendaCorte.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Informe seu nickname")]
        public string NickUsuario { get; set; }

        [Required(ErrorMessage = "Informe sua senha")]
        [DataType(DataType.Password)]
        public string Senha { get; set; }
    }
}
