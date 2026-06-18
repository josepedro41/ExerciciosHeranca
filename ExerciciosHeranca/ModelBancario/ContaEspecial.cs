namespace ExerciciosHeranca.ModelBancario
{
    public class ContaEspecial : Conta
    {
        public double Limite { get; set; }

        public ContaEspecial(Cliente cliente, double saldo, double limite) : base(cliente, saldo)
        {
            Limite = limite;
        }

        public override bool Sacar(double valor)
        {
            if (valor <= Limite + Saldo)
            {
                Saldo -= valor;
                return true;
            }
            return false;
        }
    }
}