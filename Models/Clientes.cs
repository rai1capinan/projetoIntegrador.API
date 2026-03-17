using System.ComponentModel.DataAnnotations;
using projetointegrador.API.Model;
namespace projetoIntegrador.API.Models

{
    public class Clientes
    {
        [Key]

        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve conter no máximo 100 caracteres")]

        public string Nome { get; set; }=   string.Empty;


        [Required(ErrorMessage = "O email é um valor obrigatório")]
        [EmailAddress(ErrorMessage ="Email invalido.")]
        public string Email { get; set; }= string.Empty;


        [Required(ErrorMessage = "CPF é um valor obrigatório")]
        [RegularExpression(@"\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage ="CPF deve estar no formato  XXX.XXX.XX-XX")]

        public string CPF { get; set; }=  string.Empty;


        public DateTime datacadastro { get; set; }

        public bool Ativo { get; set; }

        // Construtor para inicializar as propriedades datacadastro e Ativo.
        // quando o cliente ja enbtrar no banco de dados ele ja vai entrar como cliente ativo automaticamente.

        public List<Endereco> Enderecos { get; set; }  

        public Clientes()
        {
            datacadastro = DateTime.UtcNow;
            Ativo = true;
        }

    }
}
