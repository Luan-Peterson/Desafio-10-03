using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract class Funcionario
    {
        public string nome = "luan";

        private string cpf = "543594398543";

        private string  registro = "trabalho das 8am as 10pm";

        private float salario = 1500;


        public void baterPonto(){
            console.writeline("ponto registrado por " + nome + "cpf" + cpf );
        }

        public void receberPagamento(){
           console.Writeline("pagamento recebido, total: " + salario + registro) ;
        }

        public abstract void calcularBonificacao();
        
    }
}