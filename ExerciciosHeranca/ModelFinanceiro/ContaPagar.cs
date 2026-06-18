namespace ExerciciosHeranca.ModelFinanceiro
{
    public class ContaPagar : Titulo
    {
        public Pessoa Credor
        {
            get { return EntidadeRelacionada; }
            set { EntidadeRelacionada = value; }
        }
    }
}