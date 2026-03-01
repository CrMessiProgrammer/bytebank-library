namespace bytebank.Modelos.ADM.Funcionarios
{
    // A classe Auxiliar é uma classe concreta que herda da classe Funcionario. Ela representa um funcionário auxiliar na empresa. O construtor da classe Auxiliar chama o construtor da classe base Funcionario, passando um salário fixo de 2000 e o CPF do funcionário. A classe Auxiliar implementa o método AumentarSalario, que aumenta o salário do auxiliar em 10%, e o método getBonificacao, que retorna a bonificação do auxiliar, calculada como 20% do salário.
    public class Auxiliar : Funcionario
    {
        public Auxiliar(string cpf) : base(2000, cpf)
        {
        }

        public override void AumentarSalario()
        {
            Salario *= 1.1;
        }

        public override double getBonificacao()
        {
            return Salario * 0.2;
        }
    }
}
