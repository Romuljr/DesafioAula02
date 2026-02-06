using Aula02.Entities;
using Aula02.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula02.Inputs
{
    public class ProdutoInput
    {
        public static string LerNome()
        {
            Console.Write("Digite o nome do produto: ");
            return Console.ReadLine();
        }

        public static int LerQuantidade()
        {
            Console.Write($"Digite a quantidade: ");
            return int.Parse(Console.ReadLine());
        }

        public static decimal LerPreco()
        {
            Console.Write($"Digite o preço: ");
            return decimal.Parse(Console.ReadLine());
        }
    }
}

