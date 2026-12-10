namespace ApiExemploCurso.Controllers
{
    public class Contato
    {
        public Contato()
        {
        }

        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public DateTime DthInc { get; set; }
        public object DthAtu { get; set; }
    }
}