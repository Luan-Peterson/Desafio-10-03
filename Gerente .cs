using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public class Gerente : Funcionario
    {
           public override void calcularBonificacao(){
           console.writeline("foram acrescentados 700 reais ao salario");
           }
    }
}