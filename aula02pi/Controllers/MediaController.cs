using aula02pi.Models;
using Aula02pi.Models;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;

namespace Aula2API.Controllers

{

    [Route("[controller]")]

    [ApiController]

    public class MediaController : ControllerBase

    {

        [HttpPost("Aluno")]

        public ActionResult Post([FromBody]AlunoDTO aluno) // FromBody que vai ser json no corpo da requisi

        {
            // calcular a media
            decimal media = (aluno.Nota1 + aluno.Nota2 + aluno.Nota3 + aluno.Nota4) / 4;

            // verfifcar o status 
            string situacao = (media >= 6) ? "Aprovado" : "Reprovado";

            // criar a tdo com o resultado a ser retornado na api
            var resultado = new MediaResultadoTDO

            
            {
                Aluno = aluno.Nome,
                Media = media,
                Situacao = situacao,
            };

            return Ok(resultado);

        }
        [HttpPost("Alunos")]
        public ActionResult Post([FromBody] List<AlunoDTO> alunos) //[] NO respresenta uma lista de alunosDTO
        {
            //Criando uma lista de resultado DTO
            var resultado = new List<MediaResultadoTDO>();

            //percorrendo a Lista de Alunos
            foreach (var aluno in alunos)
            {
                // calcular a media
                decimal media = (aluno.Nota1 + aluno.Nota2 + aluno.Nota3 + aluno.Nota4) / 4;

                // verfifcar o status 
                string situacao = (media >= 6) ? "Aprovado" : "Reprovado";

                 //adicionar o resultado na lista
                resultado.Add(new MediaResultadoTDO
            {
                Aluno = aluno.Nome,
                Media = media,
                Situacao = situacao
            });
            }

            return Ok(resultado);
        }
    }

}

