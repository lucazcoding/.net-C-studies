using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Encapsular
{
    class Conta
    {
        private string _cliente;
        private double _saldo;
        private double _taxa = 10;

        public string Cliente
        {
            get { return _cliente; }
            set
            {
                if(value != "Lucas" && value!= "Beatriz")
                {
                    _cliente = "Visitante";
                    Saldo = 0;
                }
                else
                {
                    _cliente = value;
                    Saldo = 100;
                }
            }

            
        }

        public double Saldo
        {
            get { return _saldo; }
            private set { _saldo = value; }//posso atribuir o saldo apenas internamente
                                           // ou seja, dentro dessa Classe. para fins de segurança
        }


        public void Sacar(double valor)
        {
            valor += _taxa;// 10 reais da taxa 
            _saldo -= valor;
        }

        public void Depositar(double valor)
        {
            _saldo += valor;
        }
    }
}
