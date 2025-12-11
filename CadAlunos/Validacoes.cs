using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadAlunos
{
    internal class Class1
    {
        public static bool ValidaCPF(string cpf)
        {
            int soma = 0, resto, dig;

            cpf = cpf.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "").Replace(",", "");

            if (cpf.Length != 11)
            {
                return false;
            }

            for (int i = 0; i < 9; i++)
            {
                soma += int.Parse(cpf[i].ToString()) * (10 - i);
            }

            resto = soma % 11;

            if (resto < 2)
            {
                dig = 0;
            }
            else
            {
                dig = 11 - resto;
            }

            if (dig.ToString() != cpf[9].ToString())
            {
                return false;
            }

            soma = 0;

            for (int i = 0; i < 10; i++)
            {
                soma += int.Parse(cpf[i].ToString()) * (10 - i);
            }

            resto = soma % 11;

            if (resto < 2)
            {
                dig = 0;
            }
            else
            {
                dig = 11 - resto;
            }

            if (dig.ToString() != cpf[10].ToString())
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static bool ValidaRG(string rg)
        {
            int resto, soma = 0;

            rg = rg.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "").Replace(",", "");

            if (rg.Length != 9)
            {
                return false;
            }

            for (int i = 0; i < 8; i++)
            {
                soma += int.Parse(rg[i].ToString()) * (10 - i);
            }

            if ((rg[8].ToString()) == "X" || (rg[8].ToString()) == "x")
            {
                soma = soma + 1000;
            }
            else
            {
                soma = soma + ((int.Parse(rg[8].ToString()) * 100));
            }

            resto = soma % 10;

            if (resto == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool ValidaProntuario(string Prontuario)
        {
            Prontuario = Prontuario.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "").Replace(",", "");

            if (Prontuario.Length != 9)
            {
                return false;
            }

            string NumBase = Prontuario.Substring(2, 6);

            string Dig = Prontuario.Substring(8, 1).ToUpper();

            string DigVerif;

            int[] pesos = { 7, 6, 5, 4, 3, 2 };

            int soma = 0;

            int num, resto, CalcDig;

            for (int i = 0; i < pesos.Length; i++)
            {
                num = int.Parse(NumBase.ToString());
                soma += num * pesos[i];
            }

            resto = soma % 11;

            CalcDig = 11 - resto;

            if (CalcDig == 10)
            {
                DigVerif = "X";
            }
            else if (CalcDig == 11)
            {
                DigVerif = "1";
            }
            else
            {
                DigVerif = CalcDig.ToString();
            }

            if (Dig == DigVerif)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
