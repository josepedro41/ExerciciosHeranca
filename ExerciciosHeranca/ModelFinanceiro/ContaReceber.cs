namespace ExerciciosHeranca.ModelFinanceiro
{
    public class ContaReceber : Titulo
    {
        public Pessoa Cliente
        {
            get { return EntidadeRelacionada; }
            set { EntidadeRelacionada = value; }
        }
    }
}