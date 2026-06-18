namespace ExerciciosHeranca.ModelBancario
{
    public class ContaCaixinha : Conta
    {
        public ContaCaixinha(Cliente cliente) : base(cliente) { }

        public ContaCaixinha(Cliente cliente, double saldo) : base(cliente, saldo) { }

        public override void Depositar(double valor)
        {
            if (valor >= 1.0)
            {
                Saldo += valor;
                Saldo += 1.0;
            }
        }

        public override bool Sacar(double valor)
        {
            if (Saldo >= valor + 5.0)
            {
                Saldo -= valor;
                Saldo -= 5.0;
                return true;
            }
            return false;
        }
    }
}
