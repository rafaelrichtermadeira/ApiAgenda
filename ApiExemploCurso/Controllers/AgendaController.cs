using Microsoft.AspNetCore.Mvc;

using System.Security.Cryptography.X509Certificates;
using Microsoft.Data.SqlClient;

namespace ApiExemploCurso.Controllers
{
    [ApiController]
    [Route("Agenda")]
    public class AgendaController : ControllerBase
    {
        private readonly string _connectionString;
        public AgendaController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MinhaConexao");
        }
        [HttpGet]
        [Route("ExecutarSelect")]
        [ProducesResponseType(typeof(List<Contato>), 200)]
        [ProducesResponseType(404)]

        public ActionResult ExecutarSelect()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string sql = "SELECT ID, NOME, EMAIL, DTH_INC, DTH_ATU FROM CONTATO";
                con.Open();
                var command = new SqlCommand(sql, con);
                var reader = command.ExecuteReader();
                var lista = new List<Contato>();

                while (reader.Read())
                {
                    lista.Add(
                        new Contato()
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Email = reader.GetString(2),
                            DthInc = reader.GetDateTime(3),
                            DthAtu = reader.IsDBNull(4) ? null : reader.GetDateTime(4)
                        }
             );
                }
                
                if (lista.Count > 0)
                {
                    return Ok(lista);
                }
                return NotFound("Nenhum contato localizado");
            }
            }


 
        [HttpPost]
        [Route("ExecutarInsert")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public ActionResult ExecutarInsert([FromBody] Contato contato)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO CONTATO (NOME, EMAIL, DTH_INC) VALUES (@Nome, @Email, GETDATE())";
                con.Open();

                var command = new SqlCommand(sql, con);
                command.Parameters.AddWithValue("@Nome", contato.Nome);
                command.Parameters.AddWithValue("@Email", contato.Email);

                var qtdLinhasAfetadas = command.ExecuteNonQuery();

                if (qtdLinhasAfetadas > 0)
                {
                    return Ok("CONTATO INCLUIDO COM SUCESSO");
                }
                return BadRequest("ERRO AO INCLUIR CONTATO");
            }
        }

        //[HttpPost]
        [HttpPut]
        [Route("ExecutarUpdate")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public ActionResult ExecutarUpdate([FromBody] Contato contato)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE CONTATO SET NOME = @Nome, EMAIL = @Email, DTH_ATU = GETDATE() WHERE ID = @Id";
                con.Open();

                var command = new SqlCommand(sql, con);
                command.Parameters.AddWithValue("@Nome", contato.Nome);
                command.Parameters.AddWithValue("@Email", contato.Email);
                command.Parameters.AddWithValue("@Id", contato.Id);

                var qtdLinhasAfetadas = command.ExecuteNonQuery();

                if (qtdLinhasAfetadas > 0)
                {
                    return Ok("CONTATO ATUALIZADO COM SUCESSO");
                }
                return BadRequest("ERRO AO ATUALIZAR CONTATO");
            }
        }
        [HttpDelete]
        [Route("ExecutarDelete")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public ActionResult ExecutarDelete([FromBody] Contato contato)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM CONTATO WHERE ID = @Id";
                con.Open();

                var command = new SqlCommand(sql, con);
                command.Parameters.AddWithValue("@Id", contato.Id);

                var qtdLinhasAfetadas = command.ExecuteNonQuery();
                con.Close();

                if (qtdLinhasAfetadas > 0)
                {
                    return Ok("CONTATO DELETADO COM SUCESSO");
                }
                return BadRequest("ERRO AO DELETAR CONTATO");
            }
        }
    }
}
