using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OpenApi.MicrosoftExtensions;

namespace CadastroEstudanteApi.Models
{
    public class Estudante
    {

        public int Id {get;set;}
        [Required(ErrorMessage = "O nome do estudante é obrigatório")]
        public string Nome {get;set;}

    }
}