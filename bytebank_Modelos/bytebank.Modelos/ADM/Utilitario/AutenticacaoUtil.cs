using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bytebank_Modelos.bytebank.Modelos.ADM.Utilitario
{
    // 'internal' é um modificador de acesso que torna a classe acessível apenas dentro do mesmo assembly (projeto). Isso significa que outras classes ou projetos não poderão acessar diretamente a classe 'AutenticacaoUtil'. Essa é uma prática comum para encapsular funcionalidades internas e evitar que sejam expostas desnecessariamente para outros componentes do sistema.
    internal class AutenticacaoUtil
    {
        // Esse método é responsável por comparar a senha verdadeira com a senha de tentativa e retornar um valor booleano indicando se as senhas são iguais ou não.
        public bool ValidarSenha(string senhaverdadeira,
            string senhatentativa)
        {
            return senhaverdadeira.Equals(senhatentativa);
        }
    }
}
