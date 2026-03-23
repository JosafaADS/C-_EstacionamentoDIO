namespace estacionamento_projeto.Models
{
    public class Funcionario
    {
        private int _Id;
        private string _Nome;

        
        public Funcionario(int id, string nome)
        {
            
            this._Id = id;
            this._Nome = nome;
        }

        public int GetId() => this._Id;
        public string GetNome() => this._Nome;

        
    }
}