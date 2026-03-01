namespace bytebank.Modelos.Conta
{
    // 'IComparable' é uma interface que define um método de comparação para objetos do mesmo tipo.
    public class ContaCorrente:IComparable<ContaCorrente>
    {     
       
        public Cliente Titular{get;set;}
        public string Nome_Agencia{ get; set; }

        private int _numero_agencia; // convenção para campos privados é usar o prefixo "_"
        public int Numero_agencia
        {
            get
            {
                return _numero_agencia;
            }
            set
            {
                if(value <= 0)
                {

                }
                else
                {
                    _numero_agencia = value;
                }
            }
        
        }

        private string _conta; // convenção para campos privados é usar o prefixo "_"
        public string Conta
        {
            get
            {
                return _conta;
            }
            set
            {
                if(value == null)
                {
                    return;
                }
                else
                {
                    _conta = value;
                }
            }
        }

        private double saldo;
        public double Saldo
        {
            get
            {
                return saldo;
            }
            set
            {
                if (value < 0)
                {
                    return;
                }
                else
                {
                    saldo = value;
                }
            }
        }

        public bool Sacar(double valor)
        {
            if(saldo < valor)
            {
                return false;
            }
            if(valor < 0)
            {
                return false;
            }
            else
            {
                saldo = saldo - valor;
                return true;
            }
        }

        public void Depositar(double valor)
        {
            if (valor < 0)
            {
                return;
            }
            saldo = saldo + valor;
        }

        public bool Transferir(double valor,ContaCorrente destino)
        {
            if(saldo < valor)
            {
                return false;
            }
            if(valor <0)
            {
                return false;
            }
            else
            {
                saldo = saldo - valor;
                destino.saldo = destino.saldo + valor;
                return true;
            }
        }

        // O método 'CompareTo' é usado para comparar a instância atual da classe 'ContaCorrente' com outra instância do mesmo tipo. Ele retorna um valor inteiro que indica a ordem relativa dos objetos comparados.
        public int CompareTo(ContaCorrente? outro)
        {
            if (outro==null)
            {
              return 1;
            }
            else
            {
                return this.Numero_agencia.CompareTo(outro.Numero_agencia);
            }
        }

        public ContaCorrente(int numero_agencia,string conta)
        {
            Numero_agencia = numero_agencia;
            Conta = conta;
            Titular = new Cliente();
            TotalDeContasCriadas += 1;

        }

        public ContaCorrente(int numero_agencia)
        {
            Numero_agencia = numero_agencia;
            Conta = Guid.NewGuid().ToString().Substring(0, 8); // Gerar um número de conta aleatório usando um GUID e pegando os primeiros 8 caracteres
            Titular = new Cliente();
            TotalDeContasCriadas += 1;
        }


        public static int TotalDeContasCriadas { get; set; }

        // O método 'ToString' é uma sobrescrita do método padrão da classe 'Object' que retorna uma representação em string do objeto 'ContaCorrente'. Ele é usado para exibir informações relevantes sobre a conta, como número da conta, número da agência, saldo e informações do titular.
        public override string ToString()
        {

            return $" === DADOS DA CONTA === \n" +
                   $"Número da Conta : {this.Conta} \n" +
                   $"Número da Agência : {this.Numero_agencia} \n" +
                   $"Saldo da Conta: {this.Saldo} \n" +
                   $"Titular da Conta: {this.Titular.Nome} \n" +
                   $"CPF do Titular  : {this.Titular.Cpf} \n" +
                   $"Profissão do Titular: { this.Titular.Profissao}\n\n";
                   

        }


    }
}