namespace ExerciciosHeranca.ModelBancario
{
    public class Conta
    {
        public long Numero { get; set; }
        protected double Saldo { get; set; }
        protected Cliente Titular { get; set; }

        public Conta(Cliente cliente, double saldo)
        {
            Titular = cliente;
            Saldo = saldo;
        }

        public Conta(Cliente cliente)
        {
            Titular = cliente;
            Saldo = 10.00;
        }

        public virtual void Depositar(double valor)
        {
            Saldo += valor;
        }

        public virtual bool Sacar(double valor)
        {
            if (Saldo >= valor)
            {
                Saldo -= valor;
                return true;
            }
            return false;
        }

        public double GetSaldo()
        {
            return Saldo;
        }
    }
}